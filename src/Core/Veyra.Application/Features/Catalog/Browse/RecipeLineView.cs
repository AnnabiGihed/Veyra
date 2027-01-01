namespace Veyra.Application.Features.Catalog.Browse;

using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows one ingredient amount of a recipe.
/// </summary>
/// <param name="Ingredient">The ingredient.</param>
/// <param name="Quantity">The amount for all servings.</param>
/// <param name="Unit">The unit.</param>
/// <param name="IsOptional">Whether the dish works without it.</param>
/// <param name="Substitutes">What can take its place.</param>
public sealed record RecipeLineView(
	IngredientNameView Ingredient,
	decimal Quantity,
	MeasureUnit Unit,
	bool IsOptional,
	IReadOnlyList<IngredientNameView> Substitutes);
