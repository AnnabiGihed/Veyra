namespace Veyra.Application.Features.Accounts.Abstractions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names the one use of a sign-in challenge. A challenge issued for one purpose is unknown to the other
///               (ADR-0020).
/// </summary>
public enum ChallengePurpose
{
	/// <summary>
	/// Starts a device session.
	/// </summary>
	SignIn,

	/// <summary>
	/// Deletes an account from the public web page, without a session.
	/// </summary>
	AccountDeletion,
}
