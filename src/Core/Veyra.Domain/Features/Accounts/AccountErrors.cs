namespace Veyra.Domain.Features.Accounts;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists the expected failures of accounts and their device sessions.
/// </summary>
public static class AccountErrors
{
	#region Static Instances
	/// <summary>
	/// The account does not exist or was deleted.
	/// </summary>
	public static readonly Error NotFound = new("Account.NotFound", "The account does not exist.");

	/// <summary>
	/// The refresh token is unknown, expired, revoked or reused; one error keeps the cause from the caller.
	/// </summary>
	public static readonly Error SessionRefused = new("Account.Session.Refused", "Sign in again to continue.");

	/// <summary>
	/// The sign-in was not accepted.
	/// </summary>
	public static readonly Error SignInRefused = new("Account.SignIn.Refused", "The sign-in was refused.");

	/// <summary>
	/// The name is too long or holds characters that cannot be shown.
	/// </summary>
	public static readonly Error NameInvalid = new("Account.Name.Invalid", "The name must have at most 60 characters on one line.");

	/// <summary>
	/// The time zone is not a known IANA identifier.
	/// </summary>
	public static readonly Error TimeZoneUnknown = new("Account.TimeZone.Unknown", "The time zone is not a known IANA identifier.");
	#endregion
}
