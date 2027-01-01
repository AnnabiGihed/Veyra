namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says why a proposed reminder is not delivered.
/// </summary>
public enum DropReason
{
	/// <summary>
	/// The person switched that kind of reminder off.
	/// </summary>
	CategoryOff = 0,

	/// <summary>
	/// It fell in the quiet hours.
	/// </summary>
	QuietHours = 1,

	/// <summary>
	/// The day already had the most water reminders allowed.
	/// </summary>
	WaterCap = 2,

	/// <summary>
	/// The day already had the most reminders allowed.
	/// </summary>
	DailyBudget = 3,
}
