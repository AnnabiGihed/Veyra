namespace Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says how the alarm of a proposed day differs from the confirmed plan.
/// </summary>
public enum DayDifferenceKind
{
	/// <summary>
	/// The alarm is new.
	/// </summary>
	Added = 0,

	/// <summary>
	/// The alarm disappears.
	/// </summary>
	Removed = 1,

	/// <summary>
	/// The alarm moves.
	/// </summary>
	WakeMoved = 2,

	/// <summary>
	/// The alarm stays.
	/// </summary>
	Unchanged = 3,
}
