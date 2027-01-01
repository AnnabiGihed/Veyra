namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries what is recorded about a product or generic food that people log.
/// </summary>
/// <param name="Name">What the food is called, in each language.</param>
/// <param name="Brand">The maker, or <see langword="null"/> for unbranded food.</param>
/// <param name="Barcode">The EAN code.</param>
/// <param name="Nutrients">The values per 100 grams or millilitres.</param>
/// <param name="ServingSize">One serving in grams or millilitres.</param>
/// <param name="Unit">Grams or millilitres.</param>
/// <param name="Allergens">The allergens it holds.</param>
/// <param name="IngredientId">The ingredient it is a product of.</param>
/// <param name="Source">Where the nutrition values come from, such as a label.</param>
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
