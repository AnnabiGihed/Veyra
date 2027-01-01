namespace Veyra.ViewModels.Tests.Fakes;

using Veyra.ViewModels.Alarms;
using Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is the events that wait to be recorded.
/// </summary>
public sealed class FakeBacklog : IAlarmDeliveryBacklog
{
	#region Properties
	/// <summary>
	/// Gets the waiting events.
	/// </summary>
	public IList<DeliveryEvent> Items { get; } = [];
	#endregion

	#region IAlarmDeliveryBacklog Implementation
	/// <inheritdoc />
	public IReadOnlyList<DeliveryEvent> Waiting() => [.. Items];

	/// <inheritdoc />
	public void Release(DeliveryEvent item) => Items.Remove(item);
	#endregion
}
