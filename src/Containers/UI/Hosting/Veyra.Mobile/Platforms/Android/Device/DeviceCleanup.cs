namespace Veyra.Mobile.Device;

using AndroidX.Core.App;
using Veyra.ViewModels.Alarms;
using Veyra.ViewModels.Sessions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : When an account leaves the phone, silences and removes its alarms, the test and snoozed ones included, and
///               takes the app's notifications off the screen. Reminders still to come are cancelled by their coordinator.
/// </summary>
/// <param name="scheduler">Removes the alarms.</param>
public sealed class DeviceCleanup(IAlarmScheduler scheduler) : ISessionBoundData
{
	#region Public Methods
	/// <inheritdoc />
	public async Task ClearAsync(CancellationToken cancellationToken)
	{
		await scheduler
			.CancelRangeAsync(Alarms.AlarmIntents.TestCode, AlarmReconciler.MaximumRequestCode, cancellationToken)
			.ConfigureAwait(false);
		NotificationManagerCompat.From(Android.App.Application.Context)?.CancelAll();
	}
	#endregion
}
