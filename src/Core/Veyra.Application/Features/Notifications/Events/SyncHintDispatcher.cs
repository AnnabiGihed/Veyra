namespace Veyra.Application.Features.Notifications.Events;

using Pivot.Framework.Domain.Repositories;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Tells the signed-in devices of an account that something changed and records each attempt. A repeated event
///               sends nothing again to a device that already has an attempt.
/// </summary>
/// <param name="accounts">The accounts, which hold the device sessions.</param>
/// <param name="devices">The push devices.</param>
/// <param name="sender">Sends the hint.</param>
/// <param name="unitOfWork">Saves the attempts.</param>
/// <param name="clock">Stamps the attempts and tells whether a session still stands.</param>
public sealed class SyncHintDispatcher(
	IAccountRepository accounts,
	IPushDeviceRepository devices,
	IPushSender sender,
	IUnitOfWork unitOfWork,
	TimeProvider clock)
{
	#region Public Methods
	/// <summary>
	/// Hints one event to the devices whose session still stands.
	/// </summary>
	/// <param name="eventId">The identifier of the event, which together with a device identifies an attempt.</param>
	/// <param name="accountId">The account whose devices are hinted.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the attempts are saved; at once for an unknown account.</returns>
	/// <exception cref="InvalidOperationException">The attempts could not be saved; the event stays queued.</exception>
	public async Task DispatchAsync(Guid eventId, AccountId accountId, CancellationToken cancellationToken)
	{
		var account = await accounts.FindByIdAsync(accountId, cancellationToken).ConfigureAwait(false);
		if (account is null)
		{
			return;
		}

		var now = clock.GetUtcNow();
		foreach (var device in await devices.ListAsync(accountId, cancellationToken).ConfigureAwait(false))
		{
			if (!account.IsSignedIn(device.SessionFamilyId, now)
				|| await devices.HasAttemptAsync(PushAttempt.IdOf(eventId, device.Id), cancellationToken).ConfigureAwait(false))
			{
				continue;
			}

			var outcome = await sender.SendSyncHintAsync(device.Token, cancellationToken).ConfigureAwait(false);
			devices.Add(PushAttempt.Record(eventId, device.Id, outcome, now));
		}

		var saved = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		if (saved.IsFailure)
		{
			throw new InvalidOperationException($"The push attempts could not be saved: {saved.Error.Code}");
		}
	}
	#endregion
}
