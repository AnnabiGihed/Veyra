namespace Veyra.Application.Features.Retail;

using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores the shared chains and stores.
/// </summary>
public interface IStoreRepository
{
	#region Methods
	/// <summary>
	/// Lists the chains.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The chains.</returns>
	Task<IReadOnlyList<Chain>> ListChainsAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Finds a store.
	/// </summary>
	/// <param name="id">The store.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The store, or nothing.</returns>
	Task<Store?> FindAsync(StoreId id, CancellationToken cancellationToken);

	/// <summary>
	/// Finds stores by their identifiers.
	/// </summary>
	/// <param name="ids">The stores.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The stores found.</returns>
	Task<IReadOnlyList<Store>> ListByIdsAsync(IReadOnlyList<Guid> ids, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the stores within a box of latitudes and longitudes.
	/// </summary>
	/// <param name="south">The lowest latitude.</param>
	/// <param name="north">The highest latitude.</param>
	/// <param name="west">The lowest longitude.</param>
	/// <param name="east">The highest longitude.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The stores.</returns>
	Task<IReadOnlyList<Store>> ListWithinAsync(double south, double north, double west, double east, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the stores a source reported.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The key at the source and the identifier of each such store.</returns>
	Task<IReadOnlyDictionary<string, StoreId>> ListExternalAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Lists one page of stores.
	/// </summary>
	/// <param name="page">The page, from 1.</param>
	/// <param name="pageSize">The number of items on a page.</param>
	/// <param name="search">Words that all occur in the name or address, without regard to order, case and accents, or nothing for every store.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The page.</returns>
	Task<PageResult<Store>> ListAsync(int page, int pageSize, string? search, CancellationToken cancellationToken);

	/// <summary>
	/// Adds a store.
	/// </summary>
	/// <param name="store">The store.</param>
	void Add(Store store);
	#endregion
}
