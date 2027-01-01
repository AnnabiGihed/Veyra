namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the editable content of a food.
/// </summary>
/// <param name="Name">The name.</param>
/// <param name="Brand">The brand.</param>
/// <param name="Barcode">The barcode.</param>
/// <param name="Nutrients">The values per 100 units.</param>
/// <param name="ServingSize">The size of one serving.</param>
/// <param name="Unit">The unit of quantities.</param>
/// <param name="Allergens">The allergens.</param>
/// <param name="IngredientId">The ingredient the food is a form of.</param>
/// <param name="Source">The source of the content.</param>
public sealed record FoodDetails(
	LocalizedText Name,
	string? Brand,
	string? Barcode,
	Nutrients Nutrients,
	decimal ServingSize,
	MeasureUnit Unit,
	IReadOnlyList<Allergen> Allergens,
	Guid? IngredientId,
	ContentSource? Source);
