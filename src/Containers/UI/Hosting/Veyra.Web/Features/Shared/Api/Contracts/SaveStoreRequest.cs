namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a new or changed store.
/// </summary>
/// <param name="ChainId">The chain.</param>
/// <param name="Name">The name.</param>
/// <param name="Address">The address.</param>
/// <param name="Latitude">The latitude.</param>
/// <param name="Longitude">The longitude.</param>
/// <param name="Hours">The opening hours.</param>
/// <param name="PriceZone">The price zone.</param>
/// <param name="IsVerified">Whether staff checked the data.</param>
/// <param name="ExpectedVersion">The version the change builds on; none for a new record.</param>
public sealed record SaveStoreRequest(
	Guid ChainId,
	string Name,
	string Address,
	double Latitude,
	double Longitude,
	IReadOnlyList<OpeningHours> Hours,
	string? PriceZone,
	bool IsVerified,
	int? ExpectedVersion);
