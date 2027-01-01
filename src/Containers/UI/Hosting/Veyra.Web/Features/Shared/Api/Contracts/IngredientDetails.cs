namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the editable content of an ingredient.
/// </summary>
/// <param name="Name">The name.</param>
/// <param name="Nutrients">The values per 100 units.</param>
/// <param name="Allergens">The allergens.</param>
/// <param name="DietTags">The diets it fits.</param>
/// <param name="Tags">The free tags.</param>
/// <param name="Groups">The food groups.</param>
/// <param name="Unit">The unit of quantities.</param>
/// <param name="GramsPerPiece">The weight of one piece.</param>
/// <param name="ShelfLifeDays">The days it keeps.</param>
/// <param name="Aisle">The shop aisle.</param>
/// <param name="IsPantryStaple">Whether a kitchen normally has it.</param>
/// <param name="Source">The source of the content.</param>
public sealed record IngredientDetails(
	LocalizedText Name,
	Nutrients Nutrients,
	IReadOnlyList<Allergen> Allergens,
	IReadOnlyList<DietTag> DietTags,
	IReadOnlyList<string> Tags,
	IReadOnlyList<FoodGroup> Groups,
	MeasureUnit Unit,
	decimal? GramsPerPiece,
	int? ShelfLifeDays,
	Aisle Aisle,
	bool IsPantryStaple,
	ContentSource? Source);
