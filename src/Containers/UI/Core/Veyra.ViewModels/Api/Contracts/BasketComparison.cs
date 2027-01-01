namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Compares a basket over stores within one sales channel.
/// </summary>
/// <param name="Channel">Whether the prices are for buying in the shop or for an online channel.</param>
/// <param name="Ranking">The stores with a complete basket, cheapest first.</param>
/// <param name="Quotes">Every store.</param>
/// <param name="Split">Buying each item where it is cheapest across two shops, or <see langword="null"/>.</param>
public sealed record BasketComparison(
	SalesChannel Channel,
	IReadOnlyList<Guid> Ranking,
	IReadOnlyList<StoreQuote> Quotes,
	SplitBasket? Split);
