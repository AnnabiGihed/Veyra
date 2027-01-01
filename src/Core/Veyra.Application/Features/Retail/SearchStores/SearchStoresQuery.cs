namespace Veyra.Application.Features.Retail.SearchStores;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks for stores, either near a position or by a part of their name or address. A position is used for
///              this answer only.
/// </summary>
/// <param name="Latitude">The latitude; with <paramref name="Longitude"/>, instead of a text.</param>
/// <param name="Longitude">The longitude.</param>
/// <param name="RadiusKm">The radius in kilometres around the position; 10 when not given.</param>
/// <param name="Search">A part of a name or address, at least 2 characters, instead of a position.</param>
public sealed record SearchStoresQuery(double? Latitude, double? Longitude, double? RadiusKm, string? Search)
	: IQuery<StoreSearchView>;
