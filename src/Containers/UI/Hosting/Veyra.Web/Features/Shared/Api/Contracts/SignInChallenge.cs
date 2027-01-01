namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the one-time value of a Google sign-in.
/// </summary>
/// <param name="Nonce">The value the ID token must carry.</param>
/// <param name="ExpiresAtUtc">The end of its validity.</param>
public sealed record SignInChallenge(
	string Nonce,
	DateTimeOffset ExpiresAtUtc);
