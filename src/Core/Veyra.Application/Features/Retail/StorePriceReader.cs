namespace Veyra.Application.Features.Retail;

using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gathers what stores are known to charge for ingredients: their own prices, else the prices of their zone.
/// </summary>
/// <param name="products">The products.</param>
/// <param name="observations">The observations.</param>
/// <param name="clock">The clock.</param>
public sealed class StorePriceReader(IProductRepository products, IPriceObservationRepository observations, TimeProvider clock)
{
	#region Constants
	/// <summary>
	/// The age in days beyond which an observation is no longer read as a store price.
	/// </summary>
	private const int OldestUsableDays = 7;
	#endregion

	#region Public Methods
	/// <summary>
	/// Reads the offers of stores.
	/// </summary>
	/// <param name="stores">The stores.</param>
	/// <param name="ingredientIds">The ingredients.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The offers of each store.</returns>
	public async Task<IReadOnlyList<BasketStore>> ReadAsync(
		IReadOnlyList<Store> stores,
		IReadOnlyList<Guid> ingredientIds,
		CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(stores);
		var sold = await products.ListByIngredientsAsync(ingredientIds, cancellationToken).ConfigureAwait(false);
		var since = clock.GetUtcNow().AddDays(-OldestUsableDays);
		var seen = await observations.ListAcceptedAsync([.. sold.Select(product => product.Id)], since, cancellationToken).ConfigureAwait(false);
		var byProduct = sold.ToDictionary(product => product.Id);
		return [.. stores.Select(store => new BasketStore(store.Id.Value, Offers(store, seen, byProduct)))];
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Gives the offers of one store.
	/// </summary>
	/// <param name="store">The store.</param>
	/// <param name="seen">The observations.</param>
	/// <param name="products">The products.</param>
	/// <returns>The offers; a price of the store itself hides the zone price of the same product and channel.</returns>
	private static List<BasketOffer> Offers(Store store, IReadOnlyList<PriceObservation> seen, Dictionary<ProductId, Product> products)
	{
		var own = seen.Where(observation => observation.StoreId == store.Id).ToList();
		var zone = seen.Where(observation => observation.StoreId is null
			&& store.PriceZone is not null
			&& observation.ChainId == store.ChainId
			&& string.Equals(observation.PriceZone, store.PriceZone, StringComparison.Ordinal)
			&& !own.Exists(mine => mine.ProductId == observation.ProductId && mine.Channel == observation.Channel));
		List<BasketOffer> offers = [];
		foreach (var observation in own.Concat(zone))
		{
			if (observation.ProductId is { } id && products.TryGetValue(id, out var product) && product.IngredientId is { } ingredient)
			{
				offers.Add(new BasketOffer(
					id.Value,
					ingredient,
					product.PackQuantity,
					product.PackUnit,
					observation.Channel,
					observation.PriceEur,
					observation.ObservedAtUtc,
					observation.ConfirmedAtUtc,
					observation.Promotion));
			}
		}

		return offers;
	}
	#endregion
}
