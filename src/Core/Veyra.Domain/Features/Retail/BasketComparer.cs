namespace Veyra.Domain.Features.Retail;

using Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Prices a basket per store without ever borrowing the price of another store or channel.
/// </summary>
public static class BasketComparer
{
	#region Public Methods
	/// <summary>
	/// Compares a basket.
	/// </summary>
	/// <param name="lines">The lines to buy.</param>
	/// <param name="stores">The stores with their prices.</param>
	/// <param name="channel">The only channel compared.</param>
	/// <param name="now">The current time.</param>
	/// <returns>The comparison.</returns>
	public static BasketComparison Compare(IReadOnlyList<BasketLine> lines, IReadOnlyList<BasketStore> stores, SalesChannel channel, DateTimeOffset now)
	{
		ArgumentNullException.ThrowIfNull(lines);
		ArgumentNullException.ThrowIfNull(stores);
		var quotes = stores.Select(store => Quote(lines, store, channel, now)).ToList();
		var complete = quotes.Where(quote => quote.IsComplete).OrderBy(quote => quote.SubtotalEur).ThenBy(quote => quote.StoreId).ToList();
		return new BasketComparison(channel, [.. complete.Select(quote => quote.StoreId)], quotes, Split(complete));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Prices a basket in one store.
	/// </summary>
	/// <param name="lines">The lines.</param>
	/// <param name="store">The store.</param>
	/// <param name="channel">The channel.</param>
	/// <param name="now">The current time.</param>
	/// <returns>The quote.</returns>
	private static StoreQuote Quote(IReadOnlyList<BasketLine> lines, BasketStore store, SalesChannel channel, DateTimeOffset now)
	{
		var current = store.Offers.Where(offer => offer.Channel == channel)
			.GroupBy(offer => offer.ProductId)
			.Select(group => group.MaxBy(offer => PriceFreshness.KnownAt(offer.ObservedAtUtc, offer.ConfirmedAtUtc)))
			.OfType<BasketOffer>()
			.ToList();
		List<QuotedLine> priced = [];
		List<QuotedLine> estimated = [];
		List<Guid> missing = [];
		foreach (var line in lines)
		{
			var options = current.Where(offer => offer.IngredientId == line.IngredientId)
				.Select(offer => Price(line, offer, now))
				.OfType<QuotedLine>()
				.ToList();
			if (Cheapest(options.Where(option => option.Freshness <= FreshnessLevel.Recent)) is { } known)
			{
				priced.Add(known);
			}
			else if (Cheapest(options.Where(option => option.Freshness == FreshnessLevel.Stale)) is { } old)
			{
				estimated.Add(old);
			}
			else
			{
				missing.Add(line.LineId);
			}
		}

		return new StoreQuote(store.StoreId, priced.Sum(line => line.CostEur), priced, estimated, missing);
	}

	/// <summary>
	/// Prices one line with one offer.
	/// </summary>
	/// <param name="line">The line.</param>
	/// <param name="offer">The offer.</param>
	/// <param name="now">The current time.</param>
	/// <returns>The priced line, or nothing when the units do not fit or the price is too old.</returns>
	private static QuotedLine? Price(BasketLine line, BasketOffer offer, DateTimeOffset now)
	{
		var pack = UnitConverter.Convert(offer.PackQuantity, offer.PackUnit, line.Unit, line.GramsPerPiece);
		var freshness = PriceFreshness.Of(offer.ObservedAtUtc, offer.ConfirmedAtUtc, now);
		if (pack.IsFailure || pack.Value <= 0 || freshness == FreshnessLevel.Unavailable)
		{
			return null;
		}

		var packs = (int)Math.Ceiling(line.Quantity / pack.Value);
		var isReduced = offer.Promotion is { } promotion && promotion.PriceEur < offer.PriceEur && promotion.AppliesTo(packs, now);
		var price = isReduced && offer.Promotion is { } applied ? applied.PriceEur : offer.PriceEur;
		return new QuotedLine(
			line.LineId,
			offer.ProductId,
			packs,
			packs * price,
			freshness,
			PriceFreshness.KnownAt(offer.ObservedAtUtc, offer.ConfirmedAtUtc),
			isReduced);
	}

	/// <summary>
	/// Picks the cheapest of the priced options.
	/// </summary>
	/// <param name="options">The options.</param>
	/// <returns>The cheapest, or nothing.</returns>
	private static QuotedLine? Cheapest(IEnumerable<QuotedLine> options) =>
		options.OrderBy(option => option.CostEur).ThenBy(option => option.ProductId).FirstOrDefault();

	/// <summary>
	/// Splits the basket over the complete stores.
	/// </summary>
	/// <param name="complete">The complete quotes, cheapest first.</param>
	/// <returns>The split, or nothing when it saves nothing.</returns>
	private static SplitBasket? Split(List<StoreQuote> complete)
	{
		if (complete.Count < 2)
		{
			return null;
		}

		var lines = complete.SelectMany(quote => quote.Lines.Select(line => new SplitLine(line.LineId, quote.StoreId, line.CostEur)))
			.GroupBy(line => line.LineId)
			.Select(group => group.MinBy(line => line.CostEur))
			.OfType<SplitLine>()
			.ToList();
		var total = lines.Sum(line => line.CostEur);
		var saving = complete[0].SubtotalEur - total;
		return saving > 0 ? new SplitBasket(total, saving, lines) : null;
	}
	#endregion
}
