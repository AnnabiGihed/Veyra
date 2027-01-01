namespace Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the prices of one store, its own and those of its zone.
/// </summary>
/// <param name="StoreId">The store.</param>
/// <param name="Offers">The prices.</param>
public sealed record BasketStore(Guid StoreId, IReadOnlyList<BasketOffer> Offers);
