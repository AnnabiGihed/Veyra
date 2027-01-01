namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows a published ingredient in the language of the person.
/// </summary>
/// <param name="Id">The ingredient.</param>
/// <param name="Name">The name in the person's language.</param>
/// <param name="Unit">Grams or millilitres.</param>
/// <param name="GramsPerPiece">The amount of one piece.</param>
/// <param name="Aisle">The shop aisle.</param>
/// <param name="Allergens">The allergens it contains.</param>
public sealed record IngredientSummaryView(
	Guid Id,
	string Name,
	MeasureUnit Unit,
	decimal? GramsPerPiece,
	Aisle Aisle,
	IReadOnlyList<Allergen> Allergens);
