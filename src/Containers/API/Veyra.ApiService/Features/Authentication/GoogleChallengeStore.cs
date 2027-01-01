namespace Veyra.ApiService.Features.Authentication;

using Pivot.Framework.Authentication.Google.Mobile;
using Veyra.Application.Features.Accounts.Abstractions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives Pivot's Google sign-in the challenge table, so that a challenge survives a restart and works across
///               API instances. Each request says what its challenge is for before Pivot reads the table.
/// </summary>
/// <param name="challenges">The challenge table.</param>
/// <param name="clock">The clock.</param>
public sealed class GoogleChallengeStore(ISignInChallengeStore challenges, TimeProvider clock) : IGoogleSignInChallengeStore
{
	#region Constants
	/// <summary>
	/// Marks the key of a deletion challenge. Sign-in keys stay the bare hash, as those already issued are.
	/// </summary>
	private const string AccountDeletionPrefix = "account-deletion:";
	#endregion

	#region Properties
	/// <summary>
	/// Gets or sets what the challenge of this request is for.
	/// </summary>
	public ChallengePurpose? Purpose { get; set; }
	#endregion

	#region IGoogleSignInChallengeStore Implementation
	/// <inheritdoc />
	/// <exception cref="InvalidOperationException">No purpose was set.</exception>
	public async ValueTask<bool> TryStoreAsync(string nonceHash, DateTimeOffset expiresAt, CancellationToken cancellationToken) =>
		await challenges.TryCreateAsync(KeyOf(nonceHash), expiresAt, clock.GetUtcNow(), cancellationToken).ConfigureAwait(false);

	/// <inheritdoc />
	/// <exception cref="InvalidOperationException">No purpose was set.</exception>
	public async ValueTask<bool> TryConsumeAsync(string nonceHash, DateTimeOffset now, CancellationToken cancellationToken) =>
		await challenges.TrySpendAsync(KeyOf(nonceHash), now, cancellationToken).ConfigureAwait(false);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds the key under which a challenge of the purpose is stored.
	/// </summary>
	/// <param name="nonceHash">The hash of the nonce.</param>
	/// <returns>The key.</returns>
	/// <exception cref="InvalidOperationException">No purpose was set.</exception>
	private string KeyOf(string nonceHash) => Purpose switch
	{
		ChallengePurpose.SignIn => nonceHash,
		ChallengePurpose.AccountDeletion => AccountDeletionPrefix + nonceHash,
		_ => throw new InvalidOperationException("The purpose of the challenge is not set."),
	};
	#endregion
}
