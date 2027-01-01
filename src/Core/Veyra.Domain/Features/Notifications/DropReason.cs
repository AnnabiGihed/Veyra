namespace Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says why a proposed reminder is not delivered.
/// </summary>
public enum DropReason
{
	/// <summary>
	/// The person switched the kind off.
	/// </summary>
	CategoryOff = 0,

	/// <summary>
	/// It falls in the quiet hours.
	/// </summary>
	QuietHours = 1,

	/// <summary>
	/// The water settings allow no more that day.
	/// </summary>
	WaterCap = 2,

	/// <summary>
	/// The daily budget is used up.
	/// </summary>
	DailyBudget = 3,
}
