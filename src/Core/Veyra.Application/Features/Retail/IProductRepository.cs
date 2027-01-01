namespace Veyra.Application.Features.Retail;

using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores the shared retail products.
/// </summary>
public interface IProductRepository
{
	#region Methods
	/// <summary>
	/// Finds a product.
	/// </summary>
	/// <param name="id">The product.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The product, or nothing.</returns>
	Task<Product?> FindAsync(ProductId id, CancellationToken cancellationToken);

	/// <summary>
	/// Finds a product by its barcode.
	/// </summary>
	/// <param name="barcode">The barcode.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The product, or nothing.</returns>
	Task<Product?> FindByBarcodeAsync(string barcode, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the barcodes of every product.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The product of each barcode.</returns>
	Task<IReadOnlyDictionary<string, ProductId>> ListBarcodesAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Lists the products that supply ingredients.
	/// </summary>
	/// <param name="ingredientIds">The ingredients.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The products.</returns>
	Task<IReadOnlyList<Product>> ListByIngredientsAsync(IReadOnlyList<Guid> ingredientIds, CancellationToken cancellationToken);

	/// <summary>
	/// Finds products by their identifiers.
	/// </summary>
	/// <param name="ids">The products.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The products found.</returns>
	Task<IReadOnlyList<Product>> ListByIdsAsync(IReadOnlyList<Guid> ids, CancellationToken cancellationToken);

	/// <summary>
	/// Lists one page of products.
	/// </summary>
	/// <param name="page">The page, from 1.</param>
	/// <param name="pageSize">The number of items on a page.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The page.</returns>
	Task<PageResult<Product>> ListAsync(int page, int pageSize, CancellationToken cancellationToken);

	/// <summary>
	/// Adds a product.
	/// </summary>
	/// <param name="product">The product.</param>
	void Add(Product product);
	#endregion
}
