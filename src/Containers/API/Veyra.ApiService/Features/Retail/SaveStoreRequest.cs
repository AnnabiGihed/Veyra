namespace Veyra.ApiService.Features.Retail;

using Veyra.ApiService.Features.Shared;
using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a store.
/// </summary>
public sealed record SaveStoreRequest
{
	#region Properties
	/// <summary>
	/// Gets the chain.
	/// </summary>
	public required Guid ChainId { get; init; }

	/// <summary>
	/// Gets the name.
	/// </summary>
	public required string Name { get; init; }

	/// <summary>
	/// Gets the address.
	/// </summary>
	public required string Address { get; init; }

	/// <summary>
	/// Gets the latitude.
	/// </summary>
	public required double Latitude { get; init; }

	/// <summary>
	/// Gets the longitude.
	/// </summary>
	public required double Longitude { get; init; }

	/// <summary>
	/// Gets the opening hours by weekday.
	/// </summary>
	[NoNullEntries]
	public IReadOnlyList<OpeningHours> Hours { get; init; } = [];

	/// <summary>
	/// Gets the price zone.
	/// </summary>
	public string? PriceZone { get; init; }

	/// <summary>
	/// Gets a value indicating whether staff checked the store.
	/// </summary>
	public required bool IsVerified { get; init; }

	/// <summary>
	/// Gets the version that was read; needed for a change.
	/// </summary>
	public int? ExpectedVersion { get; init; }
	#endregion
}
