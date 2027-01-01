namespace Veyra.Web.Features.AccountDeletion;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names why a deletion stopped, to choose the sentence the person reads.
/// </summary>
public enum DeletionProblem
{
	/// <summary>
	/// Nothing went wrong.
	/// </summary>
	None,

	/// <summary>
	/// The person cancelled on the confirmation page.
	/// </summary>
	Cancelled,

	/// <summary>
	/// The Google sign-in did not start or did not finish.
	/// </summary>
	SignIn,

	/// <summary>
	/// The confirmation can no longer be used: it expired or was used already.
	/// </summary>
	Expired,

	/// <summary>
	/// The API did not confirm the deletion.
	/// </summary>
	Unconfirmed,

	/// <summary>
	/// The page that was posted does not show the latest sign-in of this browser.
	/// </summary>
	Replaced,
}
