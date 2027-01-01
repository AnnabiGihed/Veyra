namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries new account preferences.
/// </summary>
/// <param name="Language">The language of texts and notifications.</param>
/// <param name="TimeZoneId">The IANA identifier of the home zone, for example Europe/Brussels.</param>
public sealed record ChangePreferencesRequest(
	AppLanguage? Language,
	string TimeZoneId);
