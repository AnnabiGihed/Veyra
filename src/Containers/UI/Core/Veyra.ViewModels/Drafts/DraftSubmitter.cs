namespace Veyra.ViewModels.Drafts;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Localization;
using Veyra.ViewModels.Offline;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Hands a finished workout or night to the waiting actions and then forgets the draft.
///               Repeating it after a crash sends nothing twice, because the identifier and the content were fixed before.
/// </summary>
/// <param name="drafts">The drafts.</param>
/// <param name="outbox">The waiting actions.</param>
/// <param name="localizer">Names the action while it waits.</param>
public sealed class DraftSubmitter(IDraftStore drafts, IOfflineOutbox outbox, ILocalizer localizer)
{
	#region Public Methods
	/// <summary>
	/// Hands over what is finished.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Why something was refused, or <see cref="EnqueueOutcome.Accepted"/>.</returns>
	public async Task<EnqueueOutcome> SubmitAsync(CancellationToken cancellationToken)
	{
		var state = await drafts.ReadAsync(cancellationToken).ConfigureAwait(false);
		var outcome = EnqueueOutcome.Accepted;
		if (state.Workout?.Finished is { } workout)
		{
			outcome = await outbox
				.EnqueueAsync(OfflineActionKind.LogSession, localizer.Name(workout.Kind), workout.OperationId, workout.RecordedAtUtc, Endpoints.LogSession(workout), cancellationToken)
				.ConfigureAwait(false);
			await SettleWorkoutAsync(workout.OperationId, IsStored(outcome), cancellationToken).ConfigureAwait(false);
		}

		if (state.Night?.Finished is { } night)
		{
			var stored = await outbox
				.EnqueueAsync(OfflineActionKind.LogSleep, localizer["Night.Label"], night.OperationId, night.RecordedAtUtc, Endpoints.LogSleep(night), cancellationToken)
				.ConfigureAwait(false);

			// A refused night stays finished: the person is awake, so reminders sound, and the wake-up time is kept for the next try.
			if (IsStored(stored))
			{
				await ForgetNightAsync(night.OperationId, cancellationToken).ConfigureAwait(false);
			}

			outcome = IsStored(outcome) ? stored : outcome;
		}

		return outcome;
	}

	/// <summary>
	/// Tells whether an action waits to be sent.
	/// </summary>
	/// <param name="outcome">The answer of the waiting actions.</param>
	/// <returns><see langword="true"/> when it was stored.</returns>
	public static bool IsStored(EnqueueOutcome outcome) => outcome is EnqueueOutcome.Accepted or EnqueueOutcome.AcceptedNearCapacity;
	#endregion

	#region Private Helpers
	/// <summary>
	/// Forgets a workout that waits to be sent, or opens it again when it was refused.
	/// </summary>
	/// <param name="operationId">The workout that was handed over; a newer one stays.</param>
	/// <param name="isStored">Whether it waits to be sent.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the draft is changed.</returns>
	private async Task SettleWorkoutAsync(Guid operationId, bool isStored, CancellationToken cancellationToken) =>
		await drafts.UpdateAsync(
			state =>
			{
				if (state.Workout is not { } workout || workout.OperationId != operationId)
				{
					return state;
				}

				return state with { Workout = isStored ? null : workout with { Finished = null } };
			},
			cancellationToken).ConfigureAwait(false);

	/// <summary>
	/// Forgets a night that waits to be sent.
	/// </summary>
	/// <param name="operationId">The night that was handed over; a newer one stays.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the draft is changed.</returns>
	private async Task ForgetNightAsync(Guid operationId, CancellationToken cancellationToken) =>
		await drafts.UpdateAsync(
			state => state.Night?.OperationId == operationId ? state with { Night = null } : state,
			cancellationToken).ConfigureAwait(false);
	#endregion
}
