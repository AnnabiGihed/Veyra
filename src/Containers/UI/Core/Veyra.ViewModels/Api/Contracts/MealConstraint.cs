namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the meal constraint of the API contract.
/// </summary>
public enum MealConstraint
{
	/// <summary>
	/// No recipe fits at all.
	/// </summary>
	NoRecipe = 0,

	/// <summary>
	/// Recipes need equipment that is not there.
	/// </summary>
	Equipment = 1,

	/// <summary>
	/// Recipes take longer than allowed.
	/// </summary>
	Time = 2,

	/// <summary>
	/// Recipes contain an allergen to avoid.
	/// </summary>
	Allergen = 3,

	/// <summary>
	/// Recipes do not fit a diet.
	/// </summary>
	Diet = 4,

	/// <summary>
	/// Recipes hold disliked ingredients.
	/// </summary>
	Disliked = 5,

	/// <summary>
	/// Recipes need ingredients that cannot be had.
	/// </summary>
	Unavailable = 6,

	/// <summary>
	/// Recipes are excluded by professional guidance.
	/// </summary>
	Guidance = 7,

	/// <summary>
	/// Recipes already appear as often as allowed.
	/// </summary>
	Repetition = 8,

	/// <summary>
	/// The recipe was withdrawn from the catalogue.
	/// </summary>
	Withdrawn = 9,
}
