namespace Veyra.Application.Features.Retail.Imports;

using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Turns reported prices into stored observations, a batch at a time.
/// </summary>
/// <param name="observations">The observations.</param>
/// <param name="stores">The stores.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class PriceBatchWriter(IPriceObservationRepository observations, IStoreRepository stores, IUnitOfWork unitOfWork, TimeProvider clock)
{
	#region Constants
	/// <summary>
	/// The amounts the price column cannot hold.
	/// </summary>
	private const decimal UnstorableEur = 1_000_000m;

	/// <summary>
	/// The number of decimals an imported price is rounded to (euro cents).
	/// </summary>
	private const int PriceDecimals = 2;
	#endregion

	#region Public Methods
	/// <summary>
	/// Stores the new prices of a batch.
	/// </summary>
	/// <param name="source">The source.</param>
	/// <param name="batch">The reported prices.</param>
	/// <param name="lookups">The chains, products and stores.</param>
	/// <param name="tally">The counts, updated.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Success, or the failure of the save.</returns>
	public async Task<Result> WriteAsync(
		string source,
		IReadOnlyList<SourcePrice> batch,
		ImportContext lookups,
		PriceImportTally tally,
		CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(batch);
		ArgumentNullException.ThrowIfNull(lookups);
		ArgumentNullException.ThrowIfNull(tally);

		// Malformed rows leave first: their texts must not even reach a query.
		var readable = batch.Where(PriceTexts.AreStorable).ToList();
		tally.Quarantined += batch.Count - readable.Count;
		var known = await observations.ListKnownKeysAsync(source, [.. readable.Select(price => price.SourceKey)], cancellationToken).ConfigureAwait(false);
		var fresh = readable.Where(price => !known.Contains(price.SourceKey)).DistinctBy(price => price.SourceKey, StringComparer.Ordinal).ToList();
		tally.Known += readable.Count - fresh.Count;
		var last = await LastAcceptedAsync(fresh, lookups, cancellationToken).ConfigureAwait(false);
		List<PriceObservation> added = [];
		foreach (var price in fresh.OrderBy(price => price.ObservedAtUtc))
		{
			var observation = Observe(source, price, lookups, last);
			if (observation is null)
			{
				tally.Quarantined++;
				continue;
			}

			observations.Add(observation);
			added.Add(observation);
			tally.Accepted += observation.Status == ObservationStatus.Accepted ? 1 : 0;
			tally.Quarantined += observation.Status == ObservationStatus.Quarantined ? 1 : 0;
		}

		var saved = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		observations.Release(added);
		return saved;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads the last accepted price of every target the batch may touch.
	/// </summary>
	/// <param name="batch">The reported prices.</param>
	/// <param name="lookups">The lookups.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The last price of each target.</returns>
	private async Task<Dictionary<PriceTarget, decimal>> LastAcceptedAsync(
		List<SourcePrice> batch,
		ImportContext lookups,
		CancellationToken cancellationToken)
	{
		var products = batch.Select(price => lookups.Products.GetValueOrDefault(price.Barcode)).OfType<ProductId>().Distinct().ToList();
		var latest = await observations.ListLatestAcceptedAsync(products, cancellationToken).ConfigureAwait(false);
		return latest.ToDictionary(PriceTarget.Of, observation => observation.PriceEur);
	}

	/// <summary>
	/// Builds the observation of one reported price.
	/// </summary>
	/// <param name="source">The source.</param>
	/// <param name="price">The reported price.</param>
	/// <param name="lookups">The lookups.</param>
	/// <param name="last">The last accepted prices, updated with an accepted price.</param>
	/// <returns>The observation, or nothing when it cannot be stored at all.</returns>
	private PriceObservation? Observe(string source, SourcePrice price, ImportContext lookups, Dictionary<PriceTarget, decimal> last)
	{
		if (Math.Abs(price.PriceEur) >= UnstorableEur)
		{
			return null;
		}

		var store = StoreOf(price.Store, lookups);
		if (store is null)
		{
			return null;
		}

		var facts = new PriceFacts(
			price.Barcode,
			lookups.Products.GetValueOrDefault(price.Barcode),
			store,
			null,
			price.Channel,
			Math.Round(price.PriceEur, PriceDecimals, MidpointRounding.AwayFromZero),
			price.Currency,
			price.ObservedAtUtc,
			null,
			source,
			price.SourceKey,
			price.Promotion,
			price.ProofReference);
		var target = facts.ProductId is { } product ? new PriceTarget(product, store, null, null, facts.Channel) : null;
		decimal? previous = target is not null && last.TryGetValue(target, out var found) ? found : null;
		var reason = QuarantineRules.Check(facts, previous, clock.GetUtcNow());
		if (reason is null && target is not null)
		{
			last[target] = facts.PriceEur;
		}

		return PriceObservation.Record(facts, reason, clock.GetUtcNow());
	}

	/// <summary>
	/// Finds the store of a price, adding an unverified one for a known chain.
	/// </summary>
	/// <param name="reported">The store as reported.</param>
	/// <param name="lookups">The lookups.</param>
	/// <returns>The store, or nothing when no chain matches or the store is unusable.</returns>
	private StoreId? StoreOf(SourceStore reported, ImportContext lookups)
	{
		if (lookups.Stores.TryGetValue(reported.ExternalKey, out var known)
			|| (reported.FormerKey is { } former && lookups.Stores.TryGetValue(former, out known)))
		{
			return known;
		}

		var chain = lookups.Chains.FirstOrDefault(candidate => reported.Brand.StartsWith(candidate.Name, StringComparison.OrdinalIgnoreCase));
		if (chain is null)
		{
			return null;
		}

		var details = new StoreDetails(
			chain.Id.Value,
			reported.Name,
			reported.Address,
			reported.Latitude,
			reported.Longitude,
			[],
			null,
			false);
		var created = Store.Create(details, reported.ExternalKey);
		if (created.IsFailure)
		{
			return null;
		}

		stores.Add(created.Value);
		lookups.Stores[reported.ExternalKey] = created.Value.Id;
		return created.Value.Id;
	}
	#endregion
}
