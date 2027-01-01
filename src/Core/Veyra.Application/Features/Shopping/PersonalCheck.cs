namespace Veyra.Application.Features.Shopping;

using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Judges ingredients against what one person may have at this moment.
/// </summary>
/// <param name="Rules">The rules of the person.</param>
/// <param name="Published">The ingredients on offer.</param>
public sealed record PersonalCheck(DietaryRules Rules, IReadOnlyDictionary<Guid, IngredientDetails> Published)
{
	#region Public Methods
	/// <summary>
	/// Checks whether the person may have an ingredient.
	/// </summary>
	/// <param name="ingredientId">The ingredient.</param>
	/// <returns><see langword="true"/> when it is on offer and breaks no rule.</returns>
	public bool Allows(Guid ingredientId) => Rules.Reject(ingredientId, Published.GetValueOrDefault(ingredientId)) is null;
	#endregion
}
