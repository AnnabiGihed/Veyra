namespace Veyra.Application.Features.Accounts.Abstractions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a one-time sign-in challenge.
/// </summary>
/// <param name="Nonce">The random value the client passes to Google.</param>
/// <param name="ExpiresAtUtc">The instant after which the challenge is refused.</param>
public sealed record SignInChallenge(string Nonce, DateTimeOffset ExpiresAtUtc);
