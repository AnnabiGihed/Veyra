namespace Veyra.ViewModels.Alarms;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says how an approved alarm will reach the person on this phone.
/// </summary>
public enum AlarmDeliveryStatus
{
	/// <summary>
	/// Registered as an exact wake alarm.
	/// </summary>
	Registered = 0,

	/// <summary>
	/// Only a standard notification that may come late.
	/// </summary>
	FallbackNotification = 1,

	/// <summary>
	/// Nothing will happen.
	/// </summary>
	Missing = 2,
}
