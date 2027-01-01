namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries one ingredient line of a recipe.
/// </summary>
/// <param name="IngredientId">The ingredient.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="Unit">The unit.</param>
/// <param name="IsOptional">Whether the recipe works without it.</param>
/// <param name="SubstituteIds">The ingredients that may replace it.</param>
public sealed record RecipeLine(
	Guid IngredientId,
	decimal Quantity,
	MeasureUnit Unit,
	bool IsOptional,
	IReadOnlyList<Guid> SubstituteIds);
