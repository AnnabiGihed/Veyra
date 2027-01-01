namespace Veyra.ApiService.Features.AccountDeletions;

using System.ComponentModel.DataAnnotations;
using Veyra.ApiService.Features.Sessions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the Google ID token that proves whose account to delete.
/// </summary>
/// <param name="IdToken">The ID token that Google issued to the web client for a deletion challenge.</param>
public sealed record DeleteAccountByIdentityRequest([Required, StringLength(CreateSessionRequest.MaximumTokenLength)] string IdToken);
