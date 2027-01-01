namespace Veyra.Application.Features.Retail.Imports;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes a store as a source reports it.
/// </summary>
/// <param name="ExternalKey">The key of the store at the source.</param>
/// <param name="FormerKey">The key under which earlier imports stored it, if that differs.</param>
/// <param name="Brand">The brand of the store, matched with the chain names.</param>
/// <param name="Name">The name.</param>
/// <param name="Address">The address.</param>
/// <param name="Latitude">The latitude.</param>
/// <param name="Longitude">The longitude.</param>
public sealed record SourceStore(string ExternalKey, string? FormerKey, string Brand, string Name, string Address, double Latitude, double Longitude);
