namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes a product as sold: its pack and the ingredient it supplies.
/// </summary>
/// <param name="ChainId">The chain of an own brand, or nothing.</param>
/// <param name="Name">What the product is called.</param>
/// <param name="Barcode">The barcode, when it has one.</param>
/// <param name="PackQuantity">The content of one pack.</param>
/// <param name="PackUnit">The unit of the content.</param>
/// <param name="IngredientId">The catalogue ingredient the product supplies, when mapped.</param>
/// <param name="Aisle">Where a shop keeps it.</param>
/// <param name="Source">Where the description comes from.</param>
/// <param name="IsValid">Whether every value is within its limits.</param>
public sealed record ProductDetails(
	Guid? ChainId,
	string Name,
	string? Barcode,
	decimal PackQuantity,
	QuantityUnit PackUnit,
	Guid? IngredientId,
	Aisle Aisle,
	string Source,
	bool IsValid);
