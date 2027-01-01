namespace Veyra.Application.Features.Catalog.Browse;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows a published ingredient in the language of the person.
/// </summary>
/// <param name="Id">The ingredient.</param>
/// <param name="Name">The name.</param>
/// <param name="Unit">Grams or millilitres.</param>
/// <param name="GramsPerPiece">The amount of one piece.</param>
/// <param name="Aisle">The shop aisle.</param>
/// <param name="Allergens">The allergens.</param>
public sealed record IngredientSummaryView(
	Guid Id,
	string Name,
	MeasureUnit Unit,
	decimal? GramsPerPiece,
	Aisle Aisle,
	IReadOnlyList<Allergen> Allergens)
{
	#region Factory Methods
	/// <summary>
	/// Shows an ingredient.
	/// </summary>
	/// <param name="ingredient">The ingredient.</param>
	/// <param name="language">The language of the person.</param>
	/// <returns>The view.</returns>
	public static IngredientSummaryView From(Ingredient ingredient, AppLanguage language)
	{
		ArgumentNullException.ThrowIfNull(ingredient);
		var details = ingredient.Details;
		return new(ingredient.Id.Value, details.Name.For(language), details.Unit, details.GramsPerPiece, details.Aisle, details.Allergens);
	}
	#endregion
}
