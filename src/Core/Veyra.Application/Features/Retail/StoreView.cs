namespace Veyra.Application.Features.Retail;

using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows a store.
/// </summary>
/// <param name="Id">The store.</param>
/// <param name="Version">The version to send with a change.</param>
/// <param name="Details">The description.</param>
/// <param name="DistanceKm">The distance from the searched position, when one was given.</param>
public sealed record StoreView(Guid Id, int Version, StoreDetails Details, double? DistanceKm)
{
	#region Factory Methods
	/// <summary>
	/// Shows a store.
	/// </summary>
	/// <param name="store">The store.</param>
	/// <param name="distanceKm">The distance, when known.</param>
	/// <returns>The view.</returns>
	public static StoreView From(Store store, double? distanceKm = null)
	{
		ArgumentNullException.ThrowIfNull(store);
		var details = new StoreDetails(
			store.ChainId.Value,
			store.Name,
			store.Address,
			store.Latitude,
			store.Longitude,
			store.Hours,
			store.PriceZone,
			store.IsVerified);
		return new(store.Id.Value, store.Version, details, distanceKm);
	}
	#endregion
}
