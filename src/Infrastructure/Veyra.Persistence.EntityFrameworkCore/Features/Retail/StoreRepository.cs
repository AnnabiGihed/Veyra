namespace Veyra.Persistence.EntityFrameworkCore.Features.Retail;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Retail;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Retail;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores chains and stores in PostgreSQL.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class StoreRepository(VeyraDbContext dbContext) : IStoreRepository
{
	#region IStoreRepository Implementation
	/// <inheritdoc />
	public async Task<IReadOnlyList<Chain>> ListChainsAsync(CancellationToken cancellationToken) =>
		await dbContext.Set<Chain>().AsNoTracking().OrderBy(chain => chain.Name).ToListAsync(cancellationToken).ConfigureAwait(false);

	/// <inheritdoc />
	public Task<Store?> FindAsync(StoreId id, CancellationToken cancellationToken) =>
		dbContext.Set<Store>().FirstOrDefaultAsync(store => store.Id == id, cancellationToken);

	/// <inheritdoc />
	public async Task<IReadOnlyList<Store>> ListByIdsAsync(IReadOnlyList<Guid> ids, CancellationToken cancellationToken)
	{
		var wanted = ids.Select(id => new StoreId(id)).ToList();
		return wanted.Count == 0
			? []
			: await dbContext.Set<Store>().Where(store => wanted.Contains(store.Id)).ToListAsync(cancellationToken).ConfigureAwait(false);
	}

	/// <inheritdoc />
	public async Task<IReadOnlyList<Store>> ListWithinAsync(double south, double north, double west, double east, CancellationToken cancellationToken) =>
		await dbContext.Set<Store>().AsNoTracking()
			.Where(store => store.Latitude >= south && store.Latitude <= north && store.Longitude >= west && store.Longitude <= east)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);

	/// <inheritdoc />
	public async Task<IReadOnlyDictionary<string, StoreId>> ListExternalAsync(CancellationToken cancellationToken)
	{
		var known = await dbContext.Set<Store>().AsNoTracking()
			.Where(store => store.ExternalKey != null)
			.Select(store => new { store.ExternalKey, store.Id })
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		return known.ToDictionary(store => store.ExternalKey!, store => store.Id, StringComparer.Ordinal); // The filter keeps reported stores only.
	}

	/// <inheritdoc />
	public async Task<PageResult<Store>> ListAsync(int page, int pageSize, string? search, CancellationToken cancellationToken)
	{
		var found = dbContext.Set<Store>().AsNoTracking();
		if (!string.IsNullOrWhiteSpace(search))
		{
			// The typed text is searched as it is, so its wildcard characters are escaped.
			var escaped = search.Trim().Replace("\\", "\\\\", StringComparison.Ordinal).Replace("%", "\\%", StringComparison.Ordinal).Replace("_", "\\_", StringComparison.Ordinal);
			var pattern = $"%{escaped}%";
			found = found.Where(store => EF.Functions.ILike(store.Name, pattern, "\\") || EF.Functions.ILike(store.Address, pattern, "\\"));
		}

		var total = await found.CountAsync(cancellationToken).ConfigureAwait(false);
		var items = await found
			.OrderBy(store => store.Name).ThenBy(store => store.Id)
			.Skip((page - 1) * pageSize).Take(pageSize)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		return new PageResult<Store>(items, page, pageSize, total);
	}

	/// <inheritdoc />
	public void Add(Store store) => dbContext.Add(store);
	#endregion
}
