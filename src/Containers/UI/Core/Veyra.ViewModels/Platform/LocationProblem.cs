namespace Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Says why the phone gives no position, because the person can solve each reason in another way.
/// </summary>
public enum LocationProblem
{
	/// <summary>
	/// The app may not read the position.
	/// </summary>
	NotAllowed = 0,

	/// <summary>
	/// The phone's location is switched off, or the phone has none.
	/// </summary>
	SwitchedOff = 1,

	/// <summary>
	/// The phone found no position in time.
	/// </summary>
	NotFound = 2,
}
