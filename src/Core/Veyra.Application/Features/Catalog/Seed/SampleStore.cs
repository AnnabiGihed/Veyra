namespace Veyra.Application.Features.Catalog.Seed;

using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Describes a shipped shop.
/// </summary>
/// <param name="ExternalKey">The key of its element on OpenStreetMap, with <see cref="Store.MapKeyPrefix"/>.</param>
/// <param name="Details">The shop.</param>
public sealed record SampleStore(string ExternalKey, StoreDetails Details);
