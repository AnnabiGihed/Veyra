namespace Veyra.ViewModels.Device;

using Veyra.ViewModels.Alarms;
using Veyra.ViewModels.Reminders;
using Veyra.ViewModels.Storage;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Empties the app on the phone without reading anything that is stored, because it is used when reading fails.
/// </summary>
/// <param name="dataDirectory">The folder of the stored files.</param>
/// <param name="alarms">Cancels the alarms.</param>
/// <param name="reminders">Cancels the reminders.</param>
/// <param name="protector">Holds the key of the files.</param>
public sealed class DeviceReset(string dataDirectory, IAlarmScheduler alarms, IReminderReset reminders, IContentProtector protector) : IDeviceReset
{
	#region IDeviceReset Implementation
	/// <inheritdoc />
	public async Task ResetAsync(CancellationToken cancellationToken)
	{
		// Cancelled first: a stop in between must not leave alarms of data that is gone. Code 0 is the test alarm.
		await alarms.CancelRangeAsync(0, AlarmReconciler.MaximumRequestCode, cancellationToken).ConfigureAwait(false);
		await reminders.CancelAllAsync(cancellationToken).ConfigureAwait(false);

		// The key goes before the files. A stop in between leaves files that no longer open, which the app discards; the
		// other order could leave a broken key without any file that shows the problem.
		protector.Reset();

		// The session goes last, so that a failure before it still leaves a signed-in app.
		foreach (var name in StoredFiles.All.Reverse())
		{
			await new AtomicProtectedFile(Path.Combine(dataDirectory, name), protector).DeleteAsync(cancellationToken).ConfigureAwait(false);
		}
	}
	#endregion
}
