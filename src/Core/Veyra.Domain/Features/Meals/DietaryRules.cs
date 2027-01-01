namespace Veyra.Domain.Features.Meals;

using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the rules no planned ingredient may break.
/// </summary>
/// <param name="Allergies">Allergens that are never used.</param>
/// <param name="Diets">Diets every ingredient must suit.</param>
/// <param name="DislikedIngredientIds">Disliked ingredients.</param>
/// <param name="UnavailableIngredientIds">Ingredients not to be had.</param>
/// <param name="Guidance">What professional guidance in force excludes.</param>
public sealed record DietaryRules(
	IReadOnlyList<Allergen> Allergies,
	IReadOnlyList<DietTag> Diets,
	IReadOnlyList<Guid> DislikedIngredientIds,
	IReadOnlyList<Guid> UnavailableIngredientIds,
	GuidanceExclusions Guidance)
{
	#region Public Methods
	/// <summary>
	/// Checks one ingredient; an unknown or unpublished one is never used.
	/// </summary>
	/// <param name="ingredientId">The ingredient.</param>
	/// <param name="ingredient">Its details, or null when it is not published.</param>
	/// <returns>The rule it breaks, or null.</returns>
	public MealConstraint? Reject(Guid ingredientId, IngredientDetails? ingredient)
	{
		if (ingredient is null)
		{
			return MealConstraint.Unavailable;
		}

		if (ingredient.Allergens.Intersect(Allergies).Any())
		{
			return MealConstraint.Allergen;
		}

		if (!Diets.All(ingredient.DietTags.Contains))
		{
			return MealConstraint.Diet;
		}

		return RejectByChoice(ingredientId, ingredient);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks dislikes, availability and what guidance asks to avoid.
	/// </summary>
	/// <param name="ingredientId">The ingredient.</param>
	/// <param name="ingredient">Its details.</param>
	/// <returns>The rule it breaks, or null.</returns>
	private MealConstraint? RejectByChoice(Guid ingredientId, IngredientDetails ingredient)
	{
		if (DislikedIngredientIds.Contains(ingredientId))
		{
			return MealConstraint.Disliked;
		}

		if (UnavailableIngredientIds.Contains(ingredientId))
		{
			return MealConstraint.Unavailable;
		}

		return Guidance.Excludes(ingredientId, ingredient) ? MealConstraint.Guidance : null;
	}
	#endregion
}
