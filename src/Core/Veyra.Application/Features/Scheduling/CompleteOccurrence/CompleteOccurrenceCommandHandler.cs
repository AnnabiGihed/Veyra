namespace Veyra.Application.Features.Scheduling.CompleteOccurrence;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Operations;
using Veyra.Application.Features.Privacy;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="CompleteOccurrenceCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">Stops work for a feature that is off.</param>
/// <param name="plans">The plan revisions.</param>
/// <param name="replays">Applies the action once.</param>
/// <param name="clock">The clock.</param>
public sealed class CompleteOccurrenceCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	ISchedulePlanRepository plans,
	IReplayGuard replays,
	TimeProvider clock)
	: ICommandHandler<CompleteOccurrenceCommand>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result> Handle(CompleteOccurrenceCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Sleep, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return Result.Failure(gate.Error, gate.ResultExceptionType);
		}

		var routinesGate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Routines, cancellationToken).ConfigureAwait(false);
		if (routinesGate.IsFailure)
		{
			return Result.Failure(routinesGate.Error, routinesGate.ResultExceptionType);
		}

		var operation = ReplayableOperation.Create(request.OperationId, request.RecordedAtUtc, request.Completion);
		var applied = await replays
			.ApplyOnceAsync(context.AccountId, operation, token => ApplyAsync(request.Completion, token), cancellationToken)
			.ConfigureAwait(false);
		return applied.IsSuccess ? Result.Success() : Result.Failure(applied.Error, applied.ResultExceptionType);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Stages the completion on the revision in force.
	/// </summary>
	/// <param name="completion">What was done.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The stable identifier, or a conflict when a newer revision dropped the task, or not found.</returns>
	private async Task<Result<Guid>> ApplyAsync(OccurrenceCompletion completion, CancellationToken cancellationToken)
	{
		var active = await plans.FindActiveAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		if (active?.SetCompletion(completion.StableId, completion.IsCompleted, clock.GetUtcNow()).IsSuccess == true)
		{
			return completion.StableId;
		}

		var earlier = await plans.FindLatestWithOccurrenceAsync(context.AccountId, completion.StableId, cancellationToken).ConfigureAwait(false);
		return earlier is null
			? Result.Failure<Guid>(ScheduleErrors.OccurrenceNotFound, ResultExceptionType.NotFound)
			: ApplyToHistory(earlier, active, completion);
	}

	/// <summary>
	/// Applies a check-off made before a revision to the superseded plan, for a day the active plan no longer covers.
	/// </summary>
	/// <param name="earlier">The newest plan that holds the occurrence.</param>
	/// <param name="active">The plan in force, if any.</param>
	/// <param name="completion">The check-off.</param>
	/// <returns>The occurrence identifier, or the conflict when the active plan covers the date without the task.</returns>
	private Result<Guid> ApplyToHistory(SchedulePlan earlier, SchedulePlan? active, OccurrenceCompletion completion)
	{
		var date = earlier.Occurrences.First(task => task.StableId == completion.StableId).Date;
		if (active is null || date >= active.FromDate)
		{
			return Result.Failure<Guid>(ScheduleErrors.OccurrenceReplaced, ResultExceptionType.Conflict);
		}

		var done = earlier.SetCompletion(completion.StableId, completion.IsCompleted, clock.GetUtcNow());
		return done.IsSuccess ? completion.StableId : Result.Failure<Guid>(done.Error, done.ResultExceptionType);
	}
	#endregion
}
