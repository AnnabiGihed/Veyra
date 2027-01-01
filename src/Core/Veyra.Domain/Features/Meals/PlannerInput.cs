namespace Veyra.Domain.Features.Meals;

using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds everything a week of meals is planned from, so that the same input gives the same plan.
/// </summary>
/// <param name="Monday">The first day.</param>
/// <param name="Preferences">The preferences.</param>
/// <param name="Rules">The rules no ingredient may break.</param>
/// <param name="Recipes">The recipe versions.</param>
/// <param name="Ingredients">The published ingredients.</param>
/// <param name="Goal">The daily intake to aim for.</param>
/// <param name="Prices">Price per 100 grams or millilitres of ingredients; empty while unknown.</param>
/// <param name="Pantry">Stock per ingredient; empty while unknown.</param>
/// <param name="Seed">Varies the choice between nearly equal recipes.</param>
/// <param name="Kept">Meals that stay as they are.</param>
public sealed record PlannerInput(
	DateOnly Monday,
	MealPreferenceDetails Preferences,
	DietaryRules Rules,
	IReadOnlyList<PlannerRecipe> Recipes,
	IReadOnlyDictionary<Guid, IngredientDetails> Ingredients,
	DailyNutritionGoal Goal,
	IReadOnlyDictionary<Guid, decimal> Prices,
	IReadOnlyDictionary<Guid, decimal> Pantry,
	int Seed,
	IReadOnlyList<PlannedMeal> Kept)
{
	#region Properties
	/// <summary>
	/// Gets the first date that may change. Kept meals before it stay as they are and no new meal is added before it.
	/// </summary>
	public DateOnly FirstOpenDate { get; init; }
	#endregion
}
