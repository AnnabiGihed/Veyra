namespace Veyra.Persistence.EntityFrameworkCore.Features.Retail;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Retail;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Retail;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores retail products in PostgreSQL.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class ProductRepository(VeyraDbContext dbContext) : IProductRepository
{
	#region IProductRepository Implementation
	/// <inheritdoc />
	public Task<Product?> FindAsync(ProductId id, CancellationToken cancellationToken) =>
		dbContext.Set<Product>().FirstOrDefaultAsync(product => product.Id == id, cancellationToken);

	/// <inheritdoc />
	public Task<Product?> FindByBarcodeAsync(string barcode, CancellationToken cancellationToken) =>
		dbContext.Set<Product>().FirstOrDefaultAsync(product => product.Barcode == barcode, cancellationToken);

	/// <inheritdoc />
	public async Task<IReadOnlyDictionary<string, ProductId>> ListBarcodesAsync(CancellationToken cancellationToken)
	{
		var known = await dbContext.Set<Product>().AsNoTracking()
			.Where(product => product.Barcode != null)
			.Select(product => new { product.Barcode, product.Id })
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		return known.ToDictionary(product => product.Barcode!, product => product.Id, StringComparer.Ordinal); // The filter keeps barcodes only.
	}

	/// <inheritdoc />
	public async Task<IReadOnlyList<Product>> ListByIngredientsAsync(IReadOnlyList<Guid> ingredientIds, CancellationToken cancellationToken)
	{
		var wanted = ingredientIds.Select(id => (Guid?)id).ToList();
		return wanted.Count == 0
			? []
			: await dbContext.Set<Product>().AsNoTracking()
				.Where(product => wanted.Contains(product.IngredientId))
				.ToListAsync(cancellationToken)
				.ConfigureAwait(false);
	}

	/// <inheritdoc />
	public async Task<IReadOnlyList<Product>> ListByIdsAsync(IReadOnlyList<Guid> ids, CancellationToken cancellationToken)
	{
		var wanted = ids.Select(id => new ProductId(id)).ToList();
		return wanted.Count == 0
			? []
			: await dbContext.Set<Product>().AsNoTracking()
				.Where(product => wanted.Contains(product.Id))
				.ToListAsync(cancellationToken)
				.ConfigureAwait(false);
	}

	/// <inheritdoc />
	public async Task<PageResult<Product>> ListAsync(int page, int pageSize, CancellationToken cancellationToken)
	{
		var total = await dbContext.Set<Product>().CountAsync(cancellationToken).ConfigureAwait(false);
		var items = await dbContext.Set<Product>().AsNoTracking()
			.OrderBy(product => product.Name).ThenBy(product => product.Id)
			.Skip((page - 1) * pageSize).Take(pageSize)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		return new PageResult<Product>(items, page, pageSize, total);
	}

	/// <inheritdoc />
	public void Add(Product product) => dbContext.Add(product);
	#endregion
}
