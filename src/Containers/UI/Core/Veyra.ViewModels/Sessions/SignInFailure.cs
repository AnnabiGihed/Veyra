namespace Veyra.ViewModels.Sessions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says why a sign-in did not happen.
/// </summary>
public enum SignInFailure
{
	/// <summary>
	/// It worked.
	/// </summary>
	None = 0,

	/// <summary>
	/// The build has no Google client identifier.
	/// </summary>
	NotConfigured = 1,

	/// <summary>
	/// The person closed the account picker.
	/// </summary>
	Cancelled = 2,

	/// <summary>
	/// Google or the API refused, or could not be reached.
	/// </summary>
	Failed = 3,
}
