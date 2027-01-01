namespace Veyra.Application.Features.Accounts.Abstractions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a signed access token.
/// </summary>
/// <param name="Value">The compact token.</param>
/// <param name="ExpiresAtUtc">The instant the API stops accepting it.</param>
public sealed record AccessToken(string Value, DateTimeOffset ExpiresAtUtc);
