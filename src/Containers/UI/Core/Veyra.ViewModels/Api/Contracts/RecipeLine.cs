namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names one ingredient amount of a recipe.
/// </summary>
/// <param name="IngredientId">The ingredient used.</param>
/// <param name="Quantity">The amount for all servings of the recipe.</param>
/// <param name="Unit">The unit of the amount.</param>
/// <param name="IsOptional">Whether the dish works without it.</param>
/// <param name="SubstituteIds">Ingredients that can take its place in the same amount.</param>
public sealed record RecipeLine(
	Guid IngredientId,
	decimal Quantity,
	MeasureUnit Unit,
	bool IsOptional,
	IReadOnlyList<Guid> SubstituteIds);
