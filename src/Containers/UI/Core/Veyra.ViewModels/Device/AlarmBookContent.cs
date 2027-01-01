namespace Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is what the alarm book file holds.
/// </summary>
/// <param name="Alarms">The armed and snoozed alarms, one per request code.</param>
/// <param name="Waiting">What still has to reach the app's delivery log.</param>
/// <param name="IsDamaged">Whether the file was lost, so that the alarms must be registered again from the app's own record.</param>
public sealed record AlarmBookContent(
	IReadOnlyList<ArmedAlarm> Alarms,
	IReadOnlyList<DeliveryEvent> Waiting,
	bool IsDamaged = false);
