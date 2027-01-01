namespace Veyra.Application.Features.Accounts.Abstractions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries what Google vouches for: who signed in and through which client.
/// </summary>
/// <param name="Issuer">The issuer of the identity.</param>
/// <param name="Subject">The stable subject of the person.</param>
/// <param name="ClientId">The client the token was issued to; it separates the admin web app from the phone.</param>
public sealed record VerifiedIdentity(string Issuer, string Subject, string ClientId);
