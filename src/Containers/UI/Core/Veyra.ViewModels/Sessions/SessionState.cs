namespace Veyra.ViewModels.Sessions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says who is using the app.
/// </summary>
public enum SessionState
{
	/// <summary>
	/// Nobody is signed in.
	/// </summary>
	SignedOut = 0,

	/// <summary>
	/// An account is signed in.
	/// </summary>
	SignedIn = 1,

	/// <summary>
	/// The server ended the session; the account's unsent actions are kept until someone signs in.
	/// </summary>
	Ended = 2,

	/// <summary>
	/// The offline demo with fictional data.
	/// </summary>
	Demo = 3,
}
