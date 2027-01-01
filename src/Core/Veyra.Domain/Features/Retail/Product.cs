namespace Veyra.Domain.Features.Retail;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds one retail product.
/// </summary>
public sealed class Product : LightweightAggregateRoot<ProductId>
{
	#region Properties
	/// <summary>
	/// Gets the chain of an own brand.
	/// </summary>
	public Guid? ChainId { get; private set; }

	/// <summary>
	/// Gets the name.
	/// </summary>
	public string Name { get; private set; } = string.Empty;

	/// <summary>
	/// Gets the barcode.
	/// </summary>
	public string? Barcode { get; private set; }

	/// <summary>
	/// Gets the content of one pack.
	/// </summary>
	public decimal PackQuantity { get; private set; }

	/// <summary>
	/// Gets the unit of the content.
	/// </summary>
	public QuantityUnit PackUnit { get; private set; }

	/// <summary>
	/// Gets the ingredient the product supplies.
	/// </summary>
	public Guid? IngredientId { get; private set; }

	/// <summary>
	/// Gets the aisle.
	/// </summary>
	public Aisle Aisle { get; private set; }

	/// <summary>
	/// Gets the origin of the description.
	/// </summary>
	public string Source { get; private set; } = string.Empty;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="Product"/> class for persistence, and the factory..
	/// </summary>
	private Product()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="Product"/> class.
	/// </summary>
	/// <param name="id">The identifier of the retail product.</param>
	private Product(ProductId id)
		: base(id)
	{
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Adds a product.
	/// </summary>
	/// <param name="details">The product.</param>
	/// <param name="id">The identifier of shipped content, or <see langword="null"/> to create one.</param>
	/// <returns>The product, or <c>Retail.Product.Invalid</c>.</returns>
	public static Result<Product> Create(ProductDetails details, ProductId? id = null)
	{
		var product = new Product(id ?? ProductId.New());
		var updated = product.Update(details);
		return updated.IsSuccess ? product : Result.Failure<Product>(updated.Error, updated.ResultExceptionType);
	}
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Replaces the description, including the ingredient mapping.
	/// </summary>
	/// <param name="details">The product.</param>
	/// <returns>Success, or <c>Retail.Product.Invalid</c>.</returns>
	public Result Update(ProductDetails details)
	{
		if (details?.IsValid != true)
		{
			return Result.Failure(RetailErrors.ProductInvalid);
		}

		ChainId = details.ChainId;
		Name = details.Name;
		Barcode = details.Barcode;
		PackQuantity = details.PackQuantity;
		PackUnit = details.PackUnit;
		IngredientId = details.IngredientId;
		Aisle = details.Aisle;
		Source = details.Source;
		Version++;
		return Result.Success();
	}
	#endregion
}
