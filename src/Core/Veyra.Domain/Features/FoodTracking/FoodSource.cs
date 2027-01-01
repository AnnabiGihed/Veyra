namespace Veyra.Domain.Features.FoodTracking;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names where a logged food came from.
/// </summary>
public enum FoodSource
{
	/// <summary>
	/// A meal of the meal plan.
	/// </summary>
	PlannedMeal = 0,

	/// <summary>
	/// A shared food.
	/// </summary>
	Food = 1,

	/// <summary>
	/// A food of the person.
	/// </summary>
	CustomFood = 2,

	/// <summary>
	/// A recipe.
	/// </summary>
	Recipe = 3,

	/// <summary>
	/// Typed energy without a source.
	/// </summary>
	QuickAdd = 4,
}
