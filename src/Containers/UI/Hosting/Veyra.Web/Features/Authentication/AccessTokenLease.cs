namespace Veyra.Web.Features.Authentication;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Tells whether the API can be called for a session now, or why not: the sign-in ended, or its renewal cannot
///               happen at this moment.
/// </summary>
/// <param name="AccessToken">The token to call with, or nothing.</param>
/// <param name="IsEnded">Whether the sign-in is over.</param>
public sealed record AccessTokenLease(string? AccessToken, bool IsEnded)
{
	#region Static Instances
	/// <summary>
	/// The answer when the sign-in is over: no token, and the user must sign in again.
	/// </summary>
	public static readonly AccessTokenLease Ended = new(null, IsEnded: true);

	/// <summary>
	/// The sign-in stands, but cannot be renewed now.
	/// </summary>
	public static readonly AccessTokenLease Unavailable = new(null, IsEnded: false);
	#endregion
}
