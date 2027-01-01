namespace Veyra.Domain.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names what kept a meal from being filled; the order is the order of precedence.
/// </summary>
public enum MealConstraint
{
	/// <summary>
	/// No recipe suits this meal.
	/// </summary>
	NoRecipe = 0,

	/// <summary>
	/// The kitchen lacks the equipment.
	/// </summary>
	Equipment = 1,

	/// <summary>
	/// Nothing can be cooked in the time.
	/// </summary>
	Time = 2,

	/// <summary>
	/// Every option holds an allergen of the person.
	/// </summary>
	Allergen = 3,

	/// <summary>
	/// Nothing suits the diet.
	/// </summary>
	Diet = 4,

	/// <summary>
	/// Every option needs a disliked ingredient.
	/// </summary>
	Disliked = 5,

	/// <summary>
	/// Every option needs an ingredient that is not to be had.
	/// </summary>
	Unavailable = 6,

	/// <summary>
	/// Professional guidance asks to avoid an ingredient of every option.
	/// </summary>
	Guidance = 7,

	/// <summary>
	/// Every option already appears as often as allowed.
	/// </summary>
	Repetition = 8,

	/// <summary>
	/// The recipe was withdrawn or no longer exists.
	/// </summary>
	Withdrawn = 9,
}
