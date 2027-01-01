namespace Veyra.Persistence.EntityFrameworkCore.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores the hash of a one-time sign-in nonce until it is spent or expires.
/// </summary>
public sealed class SignInChallengeRow
{
	#region Properties
	/// <summary>
	/// Gets the hash of the nonce.
	/// </summary>
	public string NonceHash { get; }

	/// <summary>
	/// Gets the instant after which the nonce is refused.
	/// </summary>
	public DateTimeOffset ExpiresAtUtc { get; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="SignInChallengeRow"/> class.
	/// </summary>
	/// <param name="nonceHash">The hash of the nonce.</param>
	/// <param name="expiresAtUtc">The instant after which the nonce is refused.</param>
	public SignInChallengeRow(string nonceHash, DateTimeOffset expiresAtUtc)
	{
		NonceHash = nonceHash;
		ExpiresAtUtc = expiresAtUtc;
	}
	#endregion
}
