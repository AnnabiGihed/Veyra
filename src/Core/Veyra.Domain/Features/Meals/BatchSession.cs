namespace Veyra.Domain.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Summarises one cooking session of dishes made ahead.
/// </summary>
/// <param name="Date">The day.</param>
/// <param name="RecipeIds">The dishes.</param>
/// <param name="ActiveMinutes">Preparation and attended cooking, one dish after the other.</param>
/// <param name="PassiveMinutes">Unattended cooking; dishes overlap, so the longest counts.</param>
/// <param name="CleaningMinutes">Cleaning time.</param>
public sealed record BatchSession(DateOnly Date, IReadOnlyList<Guid> RecipeIds, int ActiveMinutes, int PassiveMinutes, int CleaningMinutes)
{
	#region Factory Methods
	/// <summary>
	/// Derives the sessions of a plan.
	/// </summary>
	/// <param name="meals">The meals.</param>
	/// <param name="recipes">The recipe versions of the meals.</param>
	/// <returns>The sessions in date order.</returns>
	public static IReadOnlyList<BatchSession> From(IReadOnlyList<PlannedMeal> meals, IReadOnlyList<PlannerRecipe> recipes)
	{
		ArgumentNullException.ThrowIfNull(meals);
		ArgumentNullException.ThrowIfNull(recipes);
		var batched = meals.Where(meal => meal.LeftoverOf is null && meal.Reasons.Contains(SlotReason.BatchCooked));
		var sessions = batched.GroupBy(meal => meal.CookedOn!.Value).OrderBy(session => session.Key); // A batch cooked meal has a cooking day.
		return [.. sessions.Select(session => Summarize(session.Key, [.. session], recipes))];
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Adds up the times of the dishes of one session.
	/// </summary>
	/// <param name="date">The day.</param>
	/// <param name="meals">The meals cooked then.</param>
	/// <param name="recipes">The recipe versions.</param>
	/// <returns>The session.</returns>
	private static BatchSession Summarize(DateOnly date, IReadOnlyList<PlannedMeal> meals, IReadOnlyList<PlannerRecipe> recipes)
	{
		var dishes = recipes.Where(recipe => meals.Any(meal => meal.RecipeId == recipe.Id && meal.RecipeVersion == recipe.Version)).ToList();
		return new BatchSession(
			date,
			[.. dishes.Select(dish => dish.Id)],
			dishes.Sum(dish => dish.Content.AttendedMinutes),
			dishes.Select(dish => dish.Content.PassiveCookMinutes).DefaultIfEmpty(0).Max(),
			dishes.Sum(dish => dish.Content.CleaningMinutes));
	}
	#endregion
}
