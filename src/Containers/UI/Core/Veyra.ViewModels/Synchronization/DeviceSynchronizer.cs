namespace Veyra.ViewModels.Synchronization;

using Veyra.ViewModels.Alarms;
using Veyra.ViewModels.Offline;
using Veyra.ViewModels.Platform;
using Veyra.ViewModels.Reminders;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Brings the phone and the server back in line at launch, reconnect, resume, push hint and after changes.
/// </summary>
/// <param name="queue">Sends what waits.</param>
/// <param name="alarms">Reconciles alarms.</param>
/// <param name="reminders">Reconciles reminders.</param>
public sealed class DeviceSynchronizer(IOfflineOutbox queue, IAlarmCoordinator alarms, IReminderCoordinator reminders) : IDeviceSynchronizer
{
	#region IDeviceSynchronizer Implementation
	/// <inheritdoc />
	public async Task SynchronizeAsync(CancellationToken cancellationToken)
	{
		// Waiting actions go first so that what is fetched afterwards already counts them.
		await queue.ReplayAsync(cancellationToken).ConfigureAwait(false);
		await alarms.SynchronizeAsync(cancellationToken).ConfigureAwait(false);
		await reminders.SynchronizeAsync(cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
