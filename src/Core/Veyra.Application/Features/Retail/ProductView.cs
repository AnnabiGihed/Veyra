namespace Veyra.Application.Features.Retail;

using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows a product.
/// </summary>
/// <param name="Id">The product.</param>
/// <param name="Version">The version to send with a change.</param>
/// <param name="Details">The description.</param>
public sealed record ProductView(Guid Id, int Version, ProductDetails Details)
{
	#region Factory Methods
	/// <summary>
	/// Shows a product.
	/// </summary>
	/// <param name="product">The product.</param>
	/// <returns>The view.</returns>
	public static ProductView From(Product product)
	{
		ArgumentNullException.ThrowIfNull(product);
		var details = new ProductDetails(
			product.ChainId,
			product.Name,
			product.Barcode,
			product.PackQuantity,
			product.PackUnit,
			product.IngredientId,
			product.Aisle,
			product.Source);
		return new(product.Id.Value, product.Version, details);
	}
	#endregion
}
