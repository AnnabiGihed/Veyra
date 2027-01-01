namespace Veyra.ViewModels.Api;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes why a call did not succeed, in a form every screen can show.
/// </summary>
/// <param name="Status">The HTTP status, or zero when the API did not answer.</param>
/// <param name="Code">The stable error code.</param>
/// <param name="Message">The server's explanation, used when the app has no translation for the code.</param>
public sealed record ApiError(int Status, string Code, string Message)
{
	#region Constants
	/// <summary>
	/// The code of a call that got no answer.
	/// </summary>
	public const string UnreachableCode = "App.Api.Unreachable";

	/// <summary>
	/// The code of a session the server no longer accepts.
	/// </summary>
	public const string SessionEndedCode = "App.Session.Ended";

	/// <summary>
	/// The code of a write attempted in the demo.
	/// </summary>
	public const string DemoCode = "App.Demo.ReadOnly";

	/// <summary>
	/// The code of an action recorded for another account than the one signed in.
	/// </summary>
	public const string OtherAccountCode = "App.Account.Changed";

	/// <summary>
	/// The code the server gives for a feature that is off.
	/// </summary>
	public const string FeatureDisabledCode = "Privacy.Feature.Disabled";

	/// <summary>
	/// The code of an answer this version of the app cannot read.
	/// </summary>
	public const string UnreadableCode = "App.Api.Unreadable";

	/// <summary>
	/// The code of a session that is kept but could not be renewed just now.
	/// </summary>
	public const string RenewalUnavailableCode = "App.Session.RenewalUnavailable";

	/// <summary>
	/// The code of a change that was not sent because it holds a value this version does not know.
	/// </summary>
	public const string UnknownValueCode = "App.Api.UnknownValue";

	/// <summary>
	/// The code the server gives when another change was saved at the same moment.
	/// </summary>
	public const string ConcurrencyCode = "Persistence.Concurrency";
	#endregion

	#region Properties
	/// <summary>
	/// Gets a value indicating whether the same call may succeed later: no answer, a timeout, throttling or a server fault.
	/// </summary>
	public bool IsTransient => Status is 0 or 408 or 429 or >= 500;

	/// <summary>
	/// Gets a value indicating whether two changes met, so that the same call succeeds when it is repeated.
	/// </summary>
	public bool IsConcurrencyConflict => Status == 409 && string.Equals(Code, ConcurrencyCode, StringComparison.Ordinal);

	/// <summary>
	/// Gets a value indicating whether the answer could not be read, which only an update of the app repairs.
	/// </summary>
	public bool IsUnreadable => string.Equals(Code, UnreadableCode, StringComparison.Ordinal);

	/// <summary>
	/// Gets a value indicating whether the API did not answer at all.
	/// </summary>
	public bool IsUnreachable => Status == 0 && string.Equals(Code, UnreachableCode, StringComparison.Ordinal);

	/// <summary>
	/// Gets a value indicating whether the record does not exist.
	/// </summary>
	public bool IsNotFound => Status == 404;

	/// <summary>
	/// Gets a value indicating whether the feature is off for this account.
	/// </summary>
	public bool IsFeatureOff => string.Equals(Code, FeatureDisabledCode, StringComparison.Ordinal);
	#endregion

	#region Factory Methods
	/// <summary>
	/// The API did not answer.
	/// </summary>
	/// <returns>The failure.</returns>
	public static ApiError Unreachable() => new(0, UnreachableCode, "The API did not answer.");

	/// <summary>
	/// The session is over and a new sign-in is needed.
	/// </summary>
	/// <returns>The failure.</returns>
	public static ApiError SessionEnded() => new(401, SessionEndedCode, "The session has ended.");

	/// <summary>
	/// Writes are refused in the demo.
	/// </summary>
	/// <returns>The failure.</returns>
	public static ApiError Demo() => new(403, DemoCode, "The demo is read-only.");

	/// <summary>
	/// The action belongs to another account.
	/// </summary>
	/// <returns>The failure.</returns>
	public static ApiError OtherAccount() => new(401, OtherAccountCode, "Another account is signed in.");

	/// <summary>
	/// The server answered with something this version cannot read.
	/// </summary>
	/// <param name="status">The HTTP status of the answer.</param>
	/// <returns>The failure, which is not transient.</returns>
	public static ApiError Unreadable(int status) => new(status, UnreadableCode, "The answer could not be read. Update the app.");

	/// <summary>
	/// The session is kept but no new access token could be obtained.
	/// </summary>
	/// <returns>The transient failure.</returns>
	public static ApiError RenewalUnavailable() => new(503, RenewalUnavailableCode, "The sign-in could not be renewed just now.");

	/// <summary>
	/// The app refused to send a change that holds a value it does not know.
	/// </summary>
	/// <returns>The error; nothing was sent.</returns>
	public static ApiError UnknownValue() => new(400, UnknownValueCode, "Update the app. Nothing was saved.");
	#endregion
}
