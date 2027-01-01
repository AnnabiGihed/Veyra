namespace Veyra.ApiService.Features.Accounts;

using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries new account preferences.
/// </summary>
/// <param name="Language">The language of server texts.</param>
/// <param name="TimeZoneId">The IANA identifier of the home zone, for example Europe/Brussels.</param>
public sealed record ChangePreferencesRequest([Required] AppLanguage? Language, [Required] string TimeZoneId);
