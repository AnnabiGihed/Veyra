namespace Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says what differs on one date. Values are stored, so new ones are only appended.
/// </summary>
public enum DayOverrideKind
{
	/// <summary>
	/// A day of leave.
	/// </summary>
	Leave = 0,

	/// <summary>
	/// Illness; no work and no optional tasks.
	/// </summary>
	Sick = 1,

	/// <summary>
	/// No work for another reason.
	/// </summary>
	OffWork = 2,

	/// <summary>
	/// Work from home.
	/// </summary>
	RemoteWork = 3,

	/// <summary>
	/// Work starts earlier.
	/// </summary>
	EarlyStart = 4,

	/// <summary>
	/// Work starts later.
	/// </summary>
	LateStart = 5,

	/// <summary>
	/// The commute takes longer.
	/// </summary>
	Disruption = 6,

	/// <summary>
	/// Work on a legal holiday.
	/// </summary>
	WorkOnHoliday = 7,
}
