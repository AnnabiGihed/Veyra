namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the account settings a person sees.
/// </summary>
/// <param name="AccountId">The signed-in account and its profile.</param>
/// <param name="Language">The language of server texts.</param>
/// <param name="TimeZoneId">The IANA identifier of the home zone.</param>
/// <param name="CreatedAtUtc">The instant of the first sign-in.</param>
/// <param name="Version">The number of changes to the account, which lets a client notice a newer state.</param>
/// <param name="Name">The name the person wants to be called by, or null; a copy kept by an earlier version has none.</param>
public sealed record AccountProfile(
	Guid AccountId,
	AppLanguage Language,
	string TimeZoneId,
	DateTimeOffset CreatedAtUtc,
	int Version,
	string? Name = null);
