namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the tokens of an API session. They never leave the server.
/// </summary>
/// <param name="AccessToken">The token for API requests.</param>
/// <param name="AccessTokenExpiresAtUtc">The expiry of the access token.</param>
/// <param name="RefreshToken">The single-use token that renews the session.</param>
public sealed record SessionTokens(
	string AccessToken,
	DateTimeOffset AccessTokenExpiresAtUtc,
	string RefreshToken);
