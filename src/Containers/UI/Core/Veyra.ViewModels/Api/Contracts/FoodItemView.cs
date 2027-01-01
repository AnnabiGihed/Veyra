namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows a food that can be logged.
/// </summary>
/// <param name="Id">The food.</param>
/// <param name="IsCustom">Whether it is the person's own.</param>
/// <param name="Name">The name in the person's language.</param>
/// <param name="Brand">The maker, or <see langword="null"/> for unbranded food.</param>
/// <param name="Barcode">The code.</param>
/// <param name="Unit">Grams or millilitres.</param>
/// <param name="ServingSize">The size of a serving in the unit of the food.</param>
/// <param name="PerHundred">The values per 100 grams or millilitres.</param>
/// <param name="Allergens">The allergens it contains.</param>
public sealed record FoodItemView(
	Guid Id,
	bool IsCustom,
	string Name,
	string? Brand,
	string? Barcode,
	MeasureUnit Unit,
	decimal ServingSize,
	Nutrients PerHundred,
	IReadOnlyList<Allergen> Allergens);
