namespace Veyra.ViewModels.Alarms;

using Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds what happened to alarms until the coordinator recorded it, so that every reconciliation starts from
///               what really rang.
/// </summary>
public interface IAlarmDeliveryBacklog
{
	#region Methods
	/// <summary>
	/// Lists the events still to be recorded, oldest first.
	/// </summary>
	/// <returns>The events.</returns>
	IReadOnlyList<DeliveryEvent> Waiting();

	/// <summary>
	/// Forgets a recorded event.
	/// </summary>
	/// <param name="item">The event.</param>
	void Release(DeliveryEvent item);
	#endregion
}
