namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows a store.
/// </summary>
/// <param name="Id">The store.</param>
/// <param name="Version">The version to send with a change.</param>
/// <param name="Details">The description.</param>
/// <param name="DistanceKm">The distance from the searched position, when one was given.</param>
public sealed record StoreView(
	Guid Id,
	int Version,
	StoreDetails Details,
	decimal? DistanceKm);
