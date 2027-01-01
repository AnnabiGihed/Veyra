namespace Veyra.Web.Features.Authentication;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names the claims of the sign-in cookie. The cookie holds no token.
/// </summary>
public static class StaffClaims
{
	#region Constants
	/// <summary>
	/// The claim that names the server-side session.
	/// </summary>
	public const string SessionKey = "veyra.session";

	/// <summary>
	/// The role of a signed-in staff member.
	/// </summary>
	public const string StaffRole = "staff";
	#endregion
}
