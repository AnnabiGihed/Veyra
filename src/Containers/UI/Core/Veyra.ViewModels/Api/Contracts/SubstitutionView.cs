namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows a replaced ingredient.
/// </summary>
/// <param name="Ingredient">The ingredient of the recipe.</param>
/// <param name="Replacement">The ingredient used instead.</param>
public sealed record SubstitutionView(
	IngredientNameView Ingredient,
	IngredientNameView Replacement);
