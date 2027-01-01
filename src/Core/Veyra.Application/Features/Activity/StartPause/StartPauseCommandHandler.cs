namespace Veyra.Application.Features.Activity.StartPause;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Operations;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Activity;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="StartPauseCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="activity">The pauses.</param>
/// <param name="replays">Applies a retried action once.</param>
public sealed class StartPauseCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IActivityRepository activity,
	IReplayGuard replays)
	: ICommandHandler<StartPauseCommand, PauseView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<PauseView>> Handle(StartPauseCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Activity, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<PauseView>();
		}

		var operation = ReplayableOperation.Create(request.OperationId, request.RecordedAtUtc, request.Period);
		var applied = await replays
			.ApplyOnceAsync(context.AccountId, operation, token => StartAsync(request.Period, token), cancellationToken)
			.ConfigureAwait(false);
		if (applied.IsFailure)
		{
			return applied.ForwardFailure<PauseView>();
		}

		var pauses = await activity.ListPausesAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var started = pauses.FirstOrDefault(pause => pause.Id.Value == applied.Value);
		return started is null ? Result.Failure<PauseView>(ActivityErrors.PauseNotFound, ResultExceptionType.NotFound) : PauseView.From(started);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Stages the pause for the replay guard to save.
	/// </summary>
	/// <param name="period">The reason and days.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The identifier of the pause, or the failure.</returns>
	private async Task<Result<Guid>> StartAsync(PausePeriod period, CancellationToken cancellationToken)
	{
		var pauses = await activity.ListPausesAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		if (pauses.Any(pause => pause.To is null))
		{
			return Result.Failure<Guid>(ActivityErrors.PauseOpen, ResultExceptionType.Conflict);
		}

		var created = ActivityPause.Create(context.AccountId, period.Reason, period.From, period.To);
		if (created.IsFailure)
		{
			return created.ForwardFailure<Guid>();
		}

		activity.Add(created.Value);
		return created.Value.Id.Value;
	}
	#endregion
}
