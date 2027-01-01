namespace Veyra.ApiService.Features.Retail;

using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a product and its mapping.
/// </summary>
public sealed record SaveProductRequest
{
	#region Properties
	/// <summary>
	/// Gets the chain of a chain product.
	/// </summary>
	public Guid? ChainId { get; init; }

	/// <summary>
	/// Gets the name.
	/// </summary>
	public required string Name { get; init; }

	/// <summary>
	/// Gets the barcode.
	/// </summary>
	public string? Barcode { get; init; }

	/// <summary>
	/// Gets the content of one pack.
	/// </summary>
	public required decimal PackQuantity { get; init; }

	/// <summary>
	/// Gets the unit of the content.
	/// </summary>
	public required QuantityUnit PackUnit { get; init; }

	/// <summary>
	/// Gets the ingredient the product supplies.
	/// </summary>
	public Guid? IngredientId { get; init; }

	/// <summary>
	/// Gets where a shop keeps it.
	/// </summary>
	public required Aisle Aisle { get; init; }

	/// <summary>
	/// Gets where the description came from.
	/// </summary>
	public required string Source { get; init; }

	/// <summary>
	/// Gets the version that was read; needed for a change.
	/// </summary>
	public int? ExpectedVersion { get; init; }
	#endregion
}
