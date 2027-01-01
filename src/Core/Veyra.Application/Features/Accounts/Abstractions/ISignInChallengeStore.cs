namespace Veyra.Application.Features.Accounts.Abstractions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores the hashes of one-time sign-in challenges. Each operation takes effect at once.
/// </summary>
public interface ISignInChallengeStore
{
	#region Methods
	/// <summary>
	/// Stores a challenge and removes expired ones.
	/// </summary>
	/// <param name="nonceHash">The hash of the nonce.</param>
	/// <param name="expiresAtUtc">The instant the challenge expires.</param>
	/// <param name="now">The current moment.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns><see langword="false"/> when the hash is already stored.</returns>
	Task<bool> TryCreateAsync(string nonceHash, DateTimeOffset expiresAtUtc, DateTimeOffset now, CancellationToken cancellationToken);

	/// <summary>
	/// Spends a challenge.
	/// </summary>
	/// <param name="nonceHash">The hash of the nonce.</param>
	/// <param name="now">The current moment.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns><see langword="true"/> for the one caller that spends a valid challenge.</returns>
	Task<bool> TrySpendAsync(string nonceHash, DateTimeOffset now, CancellationToken cancellationToken);
	#endregion
}
