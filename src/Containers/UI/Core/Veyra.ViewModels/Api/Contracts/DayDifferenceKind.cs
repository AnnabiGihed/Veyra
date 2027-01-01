namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says how the alarm of a proposed day differs from the confirmed plan.
/// </summary>
public enum DayDifferenceKind
{
	/// <summary>
	/// The new plan wakes on a day that had no plan.
	/// </summary>
	Added = 0,

	/// <summary>
	/// The new plan drops a day that had one.
	/// </summary>
	Removed = 1,

	/// <summary>
	/// The wake time changes.
	/// </summary>
	WakeMoved = 2,

	/// <summary>
	/// The day stays as it is.
	/// </summary>
	Unchanged = 3,
}
