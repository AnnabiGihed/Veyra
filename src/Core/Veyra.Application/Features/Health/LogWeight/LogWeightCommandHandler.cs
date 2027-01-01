namespace Veyra.Application.Features.Health.LogWeight;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.HealthConnect;
using Veyra.Application.Features.Operations;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Health;
using Veyra.Domain.Features.HealthConnect;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="LogWeightCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="weights">The weights.</param>
/// <param name="calendar">The local date.</param>
/// <param name="replays">Applies a retried action once.</param>
/// <param name="review">Withdraws targets the new weight rules out.</param>
/// <param name="deletedImports">Keeps a deleted import from coming back.</param>
public sealed class LogWeightCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IWeightRepository weights,
	AccountCalendar calendar,
	IReplayGuard replays,
	TargetEligibilityReview review,
	DeletedImports deletedImports)
	: ICommandHandler<LogWeightCommand, WeightView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<WeightView>> Handle(LogWeightCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.HealthProfile, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<WeightView>();
		}

		var weight = request.Weight;
		if (weight.Source == MeasurementSource.HealthConnect)
		{
			var import = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.HealthConnect, cancellationToken).ConfigureAwait(false);
			if (import.IsFailure)
			{
				return import.ForwardFailure<WeightView>();
			}

			if (await deletedImports.ContainsAsync(context.AccountId, ImportedRecordKind.Weight, weight.SourceId, cancellationToken).ConfigureAwait(false))
			{
				return Result.Failure<WeightView>(HealthImportErrors.RecordDeleted, ResultExceptionType.Conflict);
			}

			if (weight.SourceId is { } sourceId
				&& await weights.FindBySourceAsync(context.AccountId, sourceId, cancellationToken).ConfigureAwait(false) is { } known)
			{
				return WeightView.From(known);
			}
		}

		return await ApplyOnceAsync(request, cancellationToken).ConfigureAwait(false);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Records the weight once, however often the phone sends it.
	/// </summary>
	/// <param name="request">The command.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The stored weight, or the failure.</returns>
	private async Task<Result<WeightView>> ApplyOnceAsync(LogWeightCommand request, CancellationToken cancellationToken)
	{
		var operation = ReplayableOperation.Create(request.OperationId, request.RecordedAtUtc, request.Weight);
		var applied = await replays
			.ApplyOnceAsync(context.AccountId, operation, token => RecordAsync(request.Weight, token), cancellationToken)
			.ConfigureAwait(false);
		if (applied.IsFailure)
		{
			return applied.ForwardFailure<WeightView>();
		}

		var entry = await weights.FindAsync(context.AccountId, new WeightEntryId(applied.Value), cancellationToken).ConfigureAwait(false);
		return entry is null ? Result.Failure<WeightView>(WeightErrors.NotFound, ResultExceptionType.NotFound) : WeightView.From(entry);
	}

	/// <summary>
	/// Stages the weight and the eligibility review for the replay guard to save.
	/// </summary>
	/// <param name="weight">What was measured.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The identifier of the entry, or the failure.</returns>
	private async Task<Result<Guid>> RecordAsync(WeighIn weight, CancellationToken cancellationToken)
	{
		var today = await calendar.TodayAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var created = WeightEntry.Create(context.AccountId, weight.Date, weight.WeightKg, weight.Source, weight.SourceId, today);
		if (created.IsFailure)
		{
			return created.ForwardFailure<Guid>();
		}

		if (weight.Source == MeasurementSource.Manual
			&& await weights.HasManualAsync(context.AccountId, weight.Date, cancellationToken).ConfigureAwait(false))
		{
			return Result.Failure<Guid>(WeightErrors.DateTaken, ResultExceptionType.Conflict);
		}

		weights.Add(created.Value);
		await review.ReviewAsync(context.AccountId, new HealthChange(AddedWeights: [created.Value]), cancellationToken).ConfigureAwait(false);
		return created.Value.Id.Value;
	}
	#endregion
}
