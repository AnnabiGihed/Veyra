namespace Veyra.ApiService.Features.Authentication;

using Pivot.Framework.Authentication.Google.Mobile;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies Google sign-ins of the phone and the admin web app with Pivot's challenge and token exchange.
/// </summary>
/// <param name="exchange">Pivot's exchange.</param>
/// <param name="store">The challenge store of this request, which the exchange uses too.</param>
public sealed class GoogleSignInVerifier(GoogleMobileSignIn exchange, GoogleChallengeStore store) : IGoogleSignInVerifier
{
	#region IGoogleSignInVerifier Implementation
	/// <inheritdoc />
	public async Task<Result<SignInChallenge>> CreateChallengeAsync(ChallengePurpose purpose, CancellationToken cancellationToken)
	{
		store.Purpose = purpose;
		var challenge = await exchange.CreateChallengeAsync(cancellationToken).ConfigureAwait(false);
		return challenge.Map(issued => new SignInChallenge(issued.Nonce, issued.ExpiresAt));
	}

	/// <inheritdoc />
	public async Task<Result<VerifiedIdentity>> VerifyAsync(string idToken, ChallengePurpose purpose, CancellationToken cancellationToken)
	{
		store.Purpose = purpose;
		var identity = await exchange.ExchangeAsync(idToken, cancellationToken).ConfigureAwait(false);

		// Without an audience the client is unknown; an empty identifier matches no staff client.
		return identity.Map(verified => new VerifiedIdentity(verified.Issuer, verified.Subject, verified.Audience ?? string.Empty));
	}
	#endregion
}
