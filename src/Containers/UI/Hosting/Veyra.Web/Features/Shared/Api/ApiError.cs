namespace Veyra.Web.Features.Shared.Api;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes a refused or failed API call in words that a page can show.
/// </summary>
/// <param name="Status">The HTTP status, or 0 when the API did not answer.</param>
/// <param name="Code">The stable error code.</param>
/// <param name="Message">The readable explanation.</param>
/// <param name="FieldErrors">The messages per field of an invalid request.</param>
public sealed record ApiError(int Status, string Code, string Message, IReadOnlyList<string> FieldErrors)
{
	#region Constants
	/// <summary>
	/// The code of a call that got no answer.
	/// </summary>
	public const string UnreachableCode = "Web.Api.Unreachable";

	/// <summary>
	/// The code of a call without a usable session.
	/// </summary>
	public const string SessionEndedCode = "Web.Session.Ended";

	/// <summary>
	/// The code of a call that was not sent because the sign-in could not be renewed just now.
	/// </summary>
	public const string RenewalUnavailableCode = "Web.Session.RenewalUnavailable";
	#endregion

	#region Factory Methods
	/// <summary>
	/// Describes a call that got no answer.
	/// </summary>
	/// <returns>The error.</returns>
	public static ApiError Unreachable() => new(0, UnreachableCode, "The API did not answer. Check the connection and try again.", []);

	/// <summary>
	/// Describes a call that needs a new sign-in.
	/// </summary>
	/// <returns>The error.</returns>
	public static ApiError SessionEnded() => new(401, SessionEndedCode, "Your session has ended. Sign in again.", []);

	/// <summary>
	/// Describes a call that waits for a renewal of the sign-in.
	/// </summary>
	/// <returns>The error.</returns>
	public static ApiError RenewalUnavailable() => new(503, RenewalUnavailableCode, "The sign-in could not be renewed just now. Try again in a moment.", []);
	#endregion
}
