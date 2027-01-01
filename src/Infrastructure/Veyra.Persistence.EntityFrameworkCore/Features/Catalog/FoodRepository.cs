namespace Veyra.Persistence.EntityFrameworkCore.Features.Catalog;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Catalog;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores shared and custom foods.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class FoodRepository(VeyraDbContext dbContext) : IFoodRepository
{
	#region IFoodRepository Implementation
	/// <inheritdoc />
	public Task<Food?> FindAsync(FoodId id, CancellationToken cancellationToken) =>
		dbContext.Set<Food>().FirstOrDefaultAsync(row => row.Id == id, cancellationToken);

	/// <inheritdoc />
	public async Task<Food?> FindByBarcodeAsync(string barcode, AccountId viewer, CancellationToken cancellationToken) =>
		await dbContext.Set<Food>().AsNoTracking()
			.FirstOrDefaultAsync(row => row.Barcode == barcode && row.OwnerAccountId == viewer, cancellationToken)
			.ConfigureAwait(false)
		?? await dbContext.Set<Food>().AsNoTracking()
			.FirstOrDefaultAsync(row => row.Barcode == barcode && row.OwnerAccountId == null && row.Status == CatalogStatus.Published, cancellationToken)
			.ConfigureAwait(false);

	/// <inheritdoc />
	public Task<bool> IsBarcodeTakenAsync(string barcode, AccountId? owner, FoodId except, CancellationToken cancellationToken) =>
		dbContext.Set<Food>().AnyAsync(row => row.Barcode == barcode && row.OwnerAccountId == owner && row.Id != except, cancellationToken);

	/// <inheritdoc />
	public Task<PageResult<Food>> SearchAsync(CatalogSearch search, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(search);
		var found = dbContext.Set<Food>().AsNoTracking();
		if (search.Viewer is { } viewer)
		{
			found = found.Where(row => row.OwnerAccountId == viewer || (row.OwnerAccountId == null && row.Status == CatalogStatus.Published));
		}
		else
		{
			found = found.Where(row => row.OwnerAccountId == null);
			if (search.Status is { } status)
			{
				found = found.Where(row => row.Status == status);
			}
		}

		if (!string.IsNullOrWhiteSpace(search.Term))
		{
			var term = search.Term.Trim().ToUpperInvariant();
			found = found.Where(row => row.SearchText.Contains(term));
		}

		return found.OrderBy(row => row.SearchText).ThenBy(row => row.Id).PageAsync(search, cancellationToken);
	}

	/// <inheritdoc />
	public Task<PageResult<Food>> ListOwnAsync(AccountId owner, int page, int pageSize, CancellationToken cancellationToken) =>
		dbContext.Set<Food>().AsNoTracking()
			.Where(row => row.OwnerAccountId == owner)
			.OrderBy(row => row.SearchText).ThenBy(row => row.Id)
			.PageAsync(new CatalogSearch(null, null, owner, page, pageSize), cancellationToken);

	/// <inheritdoc />
	public async Task<IReadOnlyList<Food>> ListSharedAsync(CancellationToken cancellationToken) =>
		await dbContext.Set<Food>().AsNoTracking().Where(row => row.OwnerAccountId == null).ToListAsync(cancellationToken).ConfigureAwait(false);

	/// <inheritdoc />
	public void Add(Food food) => dbContext.Add(food);

	/// <inheritdoc />
	public void Remove(Food food) => dbContext.Remove(food);
	#endregion
}
