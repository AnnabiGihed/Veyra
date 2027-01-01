namespace Veyra.Application.Features.Catalog;

using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows staff an ingredient with every language.
/// </summary>
/// <param name="Id">The ingredient.</param>
/// <param name="Status">Its status.</param>
/// <param name="Version">The version to send with a change.</param>
/// <param name="Details">What is recorded.</param>
public sealed record IngredientRecordView(Guid Id, CatalogStatus Status, int Version, IngredientDetails Details)
{
	#region Factory Methods
	/// <summary>
	/// Shows an ingredient.
	/// </summary>
	/// <param name="ingredient">The ingredient.</param>
	/// <returns>The view.</returns>
	public static IngredientRecordView From(Ingredient ingredient)
	{
		ArgumentNullException.ThrowIfNull(ingredient);
		return new(ingredient.Id.Value, ingredient.Status, ingredient.Version, ingredient.Details);
	}
	#endregion
}
