namespace Veyra.Application.Features.Activity.LogSession;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.HealthConnect;
using Veyra.Application.Features.Operations;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Activity;
using Veyra.Domain.Features.Health;
using Veyra.Domain.Features.HealthConnect;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="LogSessionCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="activity">The sessions.</param>
/// <param name="catalog">The exercise list.</param>
/// <param name="estimator">The energy estimate.</param>
/// <param name="calendar">The time zone.</param>
/// <param name="replays">Applies a retried action once.</param>
/// <param name="deletedImports">Keeps a deleted import from coming back.</param>
/// <param name="clock">The clock.</param>
public sealed class LogSessionCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IActivityRepository activity,
	IExerciseCatalog catalog,
	ActivityEstimator estimator,
	AccountCalendar calendar,
	IReplayGuard replays,
	DeletedImports deletedImports,
	TimeProvider clock)
	: ICommandHandler<LogSessionCommand, SessionView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<SessionView>> Handle(LogSessionCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Activity, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<SessionView>();
		}

		var done = request.Activity;
		if (done.Source == MeasurementSource.HealthConnect)
		{
			var import = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.HealthConnect, cancellationToken).ConfigureAwait(false);
			if (import.IsFailure)
			{
				return import.ForwardFailure<SessionView>();
			}

			if (await deletedImports.ContainsAsync(context.AccountId, ImportedRecordKind.Workout, done.SourceId, cancellationToken).ConfigureAwait(false))
			{
				return Result.Failure<SessionView>(HealthImportErrors.RecordDeleted, ResultExceptionType.Conflict);
			}

			if (done.SourceId is { } sourceId
				&& await activity.FindSessionBySourceAsync(context.AccountId, sourceId, cancellationToken).ConfigureAwait(false) is { } known)
			{
				return SessionView.From(known, estimator.Visible());
			}
		}

		return await ApplyOnceAsync(request, cancellationToken).ConfigureAwait(false);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Records the activity once, however often the phone sends it.
	/// </summary>
	/// <param name="request">The command.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The stored session, or the failure.</returns>
	private async Task<Result<SessionView>> ApplyOnceAsync(LogSessionCommand request, CancellationToken cancellationToken)
	{
		var operation = ReplayableOperation.Create(request.OperationId, request.RecordedAtUtc, request.Activity);
		var applied = await replays
			.ApplyOnceAsync(context.AccountId, operation, token => RecordAsync(request.Activity, token), cancellationToken)
			.ConfigureAwait(false);
		if (applied.IsFailure)
		{
			return applied.ForwardFailure<SessionView>();
		}

		var session = await activity.FindSessionAsync(context.AccountId, new ActivitySessionId(applied.Value), cancellationToken).ConfigureAwait(false);
		return session is null
			? Result.Failure<SessionView>(ActivityErrors.SessionNotFound, ResultExceptionType.NotFound)
			: SessionView.From(session, estimator.Visible());
	}

	/// <summary>
	/// Stages the session for the replay guard to save.
	/// </summary>
	/// <param name="done">What was done.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The identifier of the session, or the failure.</returns>
	private async Task<Result<Guid>> RecordAsync(DoneActivity done, CancellationToken cancellationToken)
	{
		var planId = done.PlanId is { } plan ? new ActivityPlanId(plan) : null;
		if (planId is not null && await activity.FindPlanAsync(context.AccountId, planId, cancellationToken).ConfigureAwait(false) is null)
		{
			return Result.Failure<Guid>(ActivityErrors.PlanNotFound, ResultExceptionType.NotFound);
		}

		var zone = await calendar.GetZoneAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var entry = new SessionEntry(
			DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(done.StartedAtUtc, zone).DateTime),
			done.Kind,
			done.Minutes,
			done.StartedAtUtc,
			done.Source,
			done.SourceId,
			planId,
			done.Exercises);
		var estimate = await estimator.EstimateAsync(context.AccountId, done.Kind, done.Minutes, cancellationToken).ConfigureAwait(false);
		var created = ActivitySession.Create(context.AccountId, entry, estimate, clock.GetUtcNow());
		if (created.IsFailure)
		{
			return created.ForwardFailure<Guid>();
		}

		if (!created.Value.Exercises.All(IsListed))
		{
			return Result.Failure<Guid>(ActivityErrors.ExerciseUnknown);
		}

		activity.Add(created.Value);
		return created.Value.Id.Value;
	}

	/// <summary>
	/// Tells whether an exercise is the person's own, or in the list with the same measure.
	/// </summary>
	/// <param name="exercise">The exercise.</param>
	/// <returns>Whether it can be stored.</returns>
	private bool IsListed(DoneExercise exercise) =>
		exercise.Code is not { } code || catalog.Find(code)?.Measure == exercise.Measure;
	#endregion
}
