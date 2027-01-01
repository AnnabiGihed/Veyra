namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says what differs on one date. Values are stored, so new ones are only appended.
/// </summary>
public enum DayOverrideKind
{
	/// <summary>
	/// A day of holiday.
	/// </summary>
	Leave = 0,

	/// <summary>
	/// A day ill.
	/// </summary>
	Sick = 1,

	/// <summary>
	/// A day without work for another reason.
	/// </summary>
	OffWork = 2,

	/// <summary>
	/// Work from home, so without commute.
	/// </summary>
	RemoteWork = 3,

	/// <summary>
	/// Work starts earlier than usual.
	/// </summary>
	EarlyStart = 4,

	/// <summary>
	/// Work starts later than usual.
	/// </summary>
	LateStart = 5,

	/// <summary>
	/// Travel is disturbed and takes longer.
	/// </summary>
	Disruption = 6,

	/// <summary>
	/// Work on a public holiday that would otherwise be free.
	/// </summary>
	WorkOnHoliday = 7,
}
