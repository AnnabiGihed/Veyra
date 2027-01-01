namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the editable content of a store.
/// </summary>
/// <param name="ChainId">The chain.</param>
/// <param name="Name">The name.</param>
/// <param name="Address">The address.</param>
/// <param name="Latitude">The latitude.</param>
/// <param name="Longitude">The longitude.</param>
/// <param name="Hours">The opening hours.</param>
/// <param name="PriceZone">The price zone.</param>
/// <param name="IsVerified">Whether staff checked the data.</param>
public sealed record StoreDetails(
	Guid ChainId,
	string Name,
	string Address,
	double Latitude,
	double Longitude,
	IReadOnlyList<OpeningHours> Hours,
	string? PriceZone,
	bool IsVerified);
