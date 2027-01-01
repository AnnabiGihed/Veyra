namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes a store.
/// </summary>
/// <param name="ChainId">The retail chain the store belongs to.</param>
/// <param name="Name">What the store is called.</param>
/// <param name="Address">Street and town.</param>
/// <param name="Latitude">The latitude in degrees.</param>
/// <param name="Longitude">The longitude in degrees.</param>
/// <param name="Hours">The opening hours; a weekday without an entry is unknown or closed.</param>
/// <param name="PriceZone">The price zone, when the chain prices by zone.</param>
/// <param name="IsVerified">Whether staff checked the store.</param>
/// <param name="IsValid">Whether every value is within its limits.</param>
public sealed record StoreDetails(
	Guid ChainId,
	string Name,
	string Address,
	decimal Latitude,
	decimal Longitude,
	IReadOnlyList<OpeningHours> Hours,
	string? PriceZone,
	bool IsVerified,
	bool IsValid);
