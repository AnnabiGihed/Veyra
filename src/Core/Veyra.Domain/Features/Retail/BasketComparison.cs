namespace Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Compares a basket over stores within one sales channel.
/// </summary>
/// <param name="Channel">The channel.</param>
/// <param name="Ranking">The stores with a complete basket, cheapest first.</param>
/// <param name="Quotes">Every store.</param>
/// <param name="Split">The split basket, when at least two complete stores make one cheaper.</param>
public sealed record BasketComparison(SalesChannel Channel, IReadOnlyList<Guid> Ranking, IReadOnlyList<StoreQuote> Quotes, SplitBasket? Split);
