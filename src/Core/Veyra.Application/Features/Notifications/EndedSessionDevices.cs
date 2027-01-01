namespace Veyra.Application.Features.Notifications;

using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stages the removal of the push devices whose session ended, so that no token outlives its sign-in.
/// </summary>
/// <param name="devices">The push devices.</param>
public sealed class EndedSessionDevices(IPushDeviceRepository devices)
{
	#region Public Methods
	/// <summary>
	/// Stages the removal; the caller saves it together with the change of the sessions.
	/// </summary>
	/// <param name="account">The account, with its sessions as they are about to be saved.</param>
	/// <param name="now">The current instant.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the removals are staged; nothing is saved yet.</returns>
	public async Task RemoveAsync(Account account, DateTimeOffset now, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(account);
		var registered = await devices.ListAsync(account.Id, cancellationToken).ConfigureAwait(false);
		foreach (var device in registered.Where(device => !account.IsSignedIn(device.SessionFamilyId, now)))
		{
			devices.Remove(device);
		}
	}
	#endregion
}
