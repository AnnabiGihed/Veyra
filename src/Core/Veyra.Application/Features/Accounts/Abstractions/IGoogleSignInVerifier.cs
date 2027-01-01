namespace Veyra.Application.Features.Accounts.Abstractions;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies Google sign-ins against one-time challenges.
/// </summary>
public interface IGoogleSignInVerifier
{
	#region Methods
	/// <summary>
	/// Creates a one-time challenge for one purpose.
	/// </summary>
	/// <param name="purpose">What the challenge may be used for.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The challenge the client passes to Google.</returns>
	Task<Result<SignInChallenge>> CreateChallengeAsync(ChallengePurpose purpose, CancellationToken cancellationToken);

	/// <summary>
	/// Verifies a Google ID token and spends its challenge. A challenge of another purpose is refused and stays unspent.
	/// </summary>
	/// <param name="idToken">The token Google issued.</param>
	/// <param name="purpose">What the token is used for.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The verified identity, or a failure that does not tell the cause.</returns>
	Task<Result<VerifiedIdentity>> VerifyAsync(string idToken, ChallengePurpose purpose, CancellationToken cancellationToken);
	#endregion
}
