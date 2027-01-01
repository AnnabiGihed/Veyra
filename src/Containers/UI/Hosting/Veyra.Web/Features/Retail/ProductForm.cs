namespace Veyra.Web.Features.Retail;

using Veyra.Web.Features.Catalog;
using Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds a product and the ingredient it is bought as while staff create or change them.
/// </summary>
public sealed class ProductForm
{
	#region Properties
	/// <summary>
	/// Gets the identifier of the changed product, or nothing for a new one.
	/// </summary>
	public Guid? Id { get; private init; }

	/// <summary>
	/// Gets the version the change builds on, or nothing for a new product.
	/// </summary>
	public int? Version { get; private init; }

	/// <summary>
	/// Gets or sets the chain of an own brand.
	/// </summary>
	public Guid? ChainId { get; set; }

	/// <summary>
	/// Gets or sets the name.
	/// </summary>
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the barcode.
	/// </summary>
	public string Barcode { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the content of one pack.
	/// </summary>
	public decimal PackQuantity { get; set; } = 1;

	/// <summary>
	/// Gets or sets the unit of the content.
	/// </summary>
	public QuantityUnit PackUnit { get; set; }

	/// <summary>
	/// Gets or sets the ingredient the product is bought as.
	/// </summary>
	public Guid? IngredientId { get; set; }

	/// <summary>
	/// Gets or sets the shop aisle.
	/// </summary>
	public Aisle Aisle { get; set; }

	/// <summary>
	/// Gets or sets where the data comes from.
	/// </summary>
	public string Source { get; set; } = string.Empty;
	#endregion

	#region Factory Methods
	/// <summary>
	/// Fills the form from a stored product.
	/// </summary>
	/// <param name="product">The stored product.</param>
	/// <returns>The form of a change.</returns>
	public static ProductForm From(ProductView product)
	{
		ArgumentNullException.ThrowIfNull(product);
		var details = product.Details;
		return new ProductForm
		{
			Id = product.Id,
			Version = product.Version,
			ChainId = details.ChainId,
			Name = details.Name,
			Barcode = details.Barcode ?? string.Empty,
			PackQuantity = details.PackQuantity,
			PackUnit = details.PackUnit,
			IngredientId = details.IngredientId,
			Aisle = details.Aisle,
			Source = details.Source,
		};
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Builds the request that saves the product.
	/// </summary>
	/// <returns>The request.</returns>
	public SaveProductRequest ToRequest() => new(
		ChainId,
		Name.Trim(),
		FormText.Optional(Barcode),
		PackQuantity,
		PackUnit,
		IngredientId,
		Aisle,
		Source.Trim(),
		Version);
	#endregion
}
