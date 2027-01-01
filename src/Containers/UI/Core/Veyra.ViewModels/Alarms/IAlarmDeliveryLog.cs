namespace Veyra.ViewModels.Alarms;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lets the Android receiver and ringing service have what happened to alarms recorded at once; without a
///               record an alarm counts as not delivered.
/// </summary>
public interface IAlarmDeliveryLog
{
	#region Methods
	/// <summary>
	/// Records every event that waits in the <see cref="IAlarmDeliveryBacklog"/>, in order.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when they are stored; events of unknown registrations are dropped.</returns>
	Task ApplyWaitingAsync(CancellationToken cancellationToken);
	#endregion
}
