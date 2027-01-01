namespace Veyra.Application.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the tokens of a device session.
/// </summary>
/// <param name="AccessToken">The signed token for API requests.</param>
/// <param name="AccessTokenExpiresAtUtc">The instant the access token expires.</param>
/// <param name="RefreshToken">The single-use token that renews the session.</param>
public sealed record SessionTokens(string AccessToken, DateTimeOffset AccessTokenExpiresAtUtc, string RefreshToken);
