namespace Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names what an action on a sounding alarm led to.
/// </summary>
public enum AlarmOutcomeKind
{
	/// <summary>
	/// Nothing changed: the action was about an alarm that no longer exists or cannot be postponed.
	/// </summary>
	None = 0,

	/// <summary>
	/// The alarm rings again later.
	/// </summary>
	Snoozed = 1,

	/// <summary>
	/// The person ended it.
	/// </summary>
	Dismissed = 2,

	/// <summary>
	/// It ended without an answer and the person is told.
	/// </summary>
	Missed = 3,
}
