namespace Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says what happened to a ringing alarm; persisted, so values are only ever appended.
/// </summary>
public enum DeliveryEventKind
{
	/// <summary>
	/// It was delivered and started to ring.
	/// </summary>
	Delivered = 0,

	/// <summary>
	/// It was postponed.
	/// </summary>
	Snoozed = 1,

	/// <summary>
	/// It needs no more care.
	/// </summary>
	Dismissed = 2,

	/// <summary>
	/// It rang until the last snooze ran out without an answer.
	/// </summary>
	Missed = 3,
}
