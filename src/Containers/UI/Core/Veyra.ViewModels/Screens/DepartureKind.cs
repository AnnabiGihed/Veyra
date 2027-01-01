namespace Veyra.ViewModels.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names the two ways of leaving that remove everything from the phone.
/// </summary>
public enum DepartureKind
{
	/// <summary>
	/// Sign out this device.
	/// </summary>
	SignOut = 0,

	/// <summary>
	/// The account and everything in it is removed.
	/// </summary>
	DeleteAccount = 1,
}
