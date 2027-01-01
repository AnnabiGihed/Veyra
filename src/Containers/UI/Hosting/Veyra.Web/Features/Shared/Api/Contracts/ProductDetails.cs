namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the editable content of a product and its ingredient mapping.
/// </summary>
/// <param name="ChainId">The chain of an own brand.</param>
/// <param name="Name">The name.</param>
/// <param name="Barcode">The barcode.</param>
/// <param name="PackQuantity">The content of one pack.</param>
/// <param name="PackUnit">The unit of the content.</param>
/// <param name="IngredientId">The ingredient the product is bought as.</param>
/// <param name="Aisle">The shop aisle.</param>
/// <param name="Source">Where the data comes from.</param>
public sealed record ProductDetails(
	Guid? ChainId,
	string Name,
	string? Barcode,
	decimal PackQuantity,
	QuantityUnit PackUnit,
	Guid? IngredientId,
	Aisle Aisle,
	string Source);
