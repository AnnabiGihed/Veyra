namespace Veyra.Persistence.EntityFrameworkCore.Features.Retail;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Retail;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Retail;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores price observations in PostgreSQL.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class PriceObservationRepository(VeyraDbContext dbContext) : IPriceObservationRepository
{
	#region IPriceObservationRepository Implementation
	/// <inheritdoc />
	public Task<PriceObservation?> FindAsync(PriceObservationId id, CancellationToken cancellationToken) =>
		dbContext.Set<PriceObservation>().FirstOrDefaultAsync(observation => observation.Id == id, cancellationToken);

	/// <inheritdoc />
	public async Task<IReadOnlySet<string>> ListKnownKeysAsync(string source, IReadOnlyList<string> keys, CancellationToken cancellationToken)
	{
		var known = await dbContext.Set<PriceObservation>()
			.Where(observation => observation.Source == source && keys.Contains(observation.SourceKey))
			.Select(observation => observation.SourceKey)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		return known.ToHashSet(StringComparer.Ordinal);
	}

	/// <inheritdoc />
	public async Task<IReadOnlyList<PriceObservation>> ListAcceptedAsync(
		IReadOnlyList<ProductId> productIds,
		DateTimeOffset since,
		CancellationToken cancellationToken)
	{
		var wanted = productIds.ToList();
		return wanted.Count == 0
			? []
			: await dbContext.Set<PriceObservation>().AsNoTracking()
				.Where(observation => observation.Status == ObservationStatus.Accepted
					&& wanted.Contains(observation.ProductId!) // A missing product never matches.
					&& (observation.ObservedAtUtc >= since || observation.ConfirmedAtUtc >= since))
				.ToListAsync(cancellationToken)
				.ConfigureAwait(false);
	}

	/// <inheritdoc />
	public async Task<IReadOnlyList<PriceObservation>> ListLatestAcceptedAsync(IReadOnlyList<ProductId> productIds, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(productIds);
		if (productIds.Count == 0)
		{
			return [];
		}

		// The order matches the index, so one row per product and place is read instead of the history. 0 is Accepted.
		var wanted = productIds.Select(id => id.Value).ToArray();
		return await dbContext.Set<PriceObservation>()
			.FromSql($"""
				SELECT DISTINCT ON ("ProductId", "StoreId", "ChainId", "PriceZone", "Channel") *
				FROM retail.price_observations
				WHERE "Status" = 0 AND "ProductId" = ANY({wanted})
				ORDER BY "ProductId", "StoreId", "ChainId", "PriceZone", "Channel", "ObservedAtUtc" DESC
				""")
			.AsNoTracking()
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
	}

	/// <inheritdoc />
	public async Task<IReadOnlyList<PriceObservation>> ListUnknownBarcodeAsync(string barcode, CancellationToken cancellationToken) =>
		await dbContext.Set<PriceObservation>()
			.Where(observation => observation.Barcode == barcode
				&& observation.Status == ObservationStatus.Quarantined
				&& observation.QuarantineReason == QuarantineReason.UnknownBarcode)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);

	/// <inheritdoc />
	public async Task<PageResult<PriceObservation>> ListAsync(ObservationStatus? status, int page, int pageSize, CancellationToken cancellationToken)
	{
		var query = dbContext.Set<PriceObservation>().AsNoTracking().Where(observation => status == null || observation.Status == status);
		var total = await query.CountAsync(cancellationToken).ConfigureAwait(false);
		var items = await query
			.OrderByDescending(observation => observation.ImportedAtUtc).ThenBy(observation => observation.Id)
			.Skip((page - 1) * pageSize).Take(pageSize)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		return new PageResult<PriceObservation>(items, page, pageSize, total);
	}

	/// <inheritdoc />
	public void Add(PriceObservation observation) => dbContext.Add(observation);

	/// <inheritdoc />
	public void Release(IReadOnlyList<PriceObservation> observations)
	{
		ArgumentNullException.ThrowIfNull(observations);
		foreach (var observation in observations)
		{
			dbContext.Entry(observation).State = EntityState.Detached;
		}
	}
	#endregion
}
