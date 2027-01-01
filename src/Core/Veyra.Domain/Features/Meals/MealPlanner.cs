namespace Veyra.Domain.Features.Meals;

using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Plans a week of meals from recipes without any input or output of its own.
/// </summary>
public static class MealPlanner
{
	#region Constants
	/// <summary>
	/// The days of a week.
	/// </summary>
	private const int DaysPerWeek = 7;
	#endregion

	#region Public Methods
	/// <summary>
	/// Plans every meal of the week; kept meals stay unless they now break a safety or availability rule.
	/// </summary>
	/// <param name="input">Everything the plan depends on.</param>
	/// <returns>The meals in date and meal order.</returns>
	public static IReadOnlyList<PlannedMeal> Plan(PlannerInput input)
	{
		ArgumentNullException.ThrowIfNull(input);
		var week = new PlanningWeek(input);
		for (var offset = 0; offset < DaysPerWeek; offset++)
		{
			var date = input.Monday.AddDays(offset);
			var kinds = input.Preferences.MealKinds.Concat(input.Kept.Where(meal => meal.Date == date).Select(meal => meal.Kind));
			foreach (var kind in kinds.Distinct().Order())
			{
				week.Fill(date, kind);
			}
		}

		return week.Meals();
	}

	/// <summary>
	/// Lists what else could be cooked at one meal, best first.
	/// </summary>
	/// <param name="input">The input, whose kept meals are the current week.</param>
	/// <param name="date">The day.</param>
	/// <param name="kind">The meal.</param>
	/// <returns>The candidates; the recipe planned there now is left out.</returns>
	public static IReadOnlyList<PlannedMeal> Alternatives(PlannerInput input, DateOnly date, MealKind kind)
	{
		ArgumentNullException.ThrowIfNull(input);
		var current = input.Kept.FirstOrDefault(meal => meal.Date == date && meal.Kind == kind)?.RecipeId;
		var others = input with { Kept = [.. input.Kept.Where(meal => meal.Date != date || meal.Kind != kind)] };
		return [.. new PlanningWeek(others).Candidates(date, kind).Meals.Where(meal => meal.RecipeId != current)];
	}

	/// <summary>
	/// Lists what a new proposal carries over: the days gone by, the locked meals and the cooked meals locked leftovers come from.
	/// </summary>
	/// <param name="meals">The meals in force.</param>
	/// <param name="today">Today where the person lives.</param>
	/// <returns>The meals to keep.</returns>
	public static IReadOnlyList<PlannedMeal> CarriedOver(IReadOnlyList<PlannedMeal> meals, DateOnly today)
	{
		ArgumentNullException.ThrowIfNull(meals);
		return [.. meals.Where(meal => IsCarriedOver(meal, meals, today))];
	}

	/// <summary>
	/// Lists what a regeneration keeps: what a proposal carries over, and the meals eaten out or skipped.
	/// </summary>
	/// <param name="meals">The meals in force.</param>
	/// <param name="today">Today where the person lives.</param>
	/// <returns>The meals to keep.</returns>
	public static IReadOnlyList<PlannedMeal> KeptForRegeneration(IReadOnlyList<PlannedMeal> meals, DateOnly today)
	{
		ArgumentNullException.ThrowIfNull(meals);
		return [.. meals.Where(meal => meal.State is SlotState.EatingOut or SlotState.Skipped || IsCarriedOver(meal, meals, today))];
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks whether a meal survives any replanning.
	/// </summary>
	/// <param name="meal">The meal.</param>
	/// <param name="meals">The meals in force.</param>
	/// <param name="today">Today where the person lives.</param>
	/// <returns>Whether it is kept.</returns>
	private static bool IsCarriedOver(PlannedMeal meal, IReadOnlyList<PlannedMeal> meals, DateOnly today) =>
		meal.Date < today
		|| meal.IsLocked
		|| meals.Any(other => other.IsLocked && other.LeftoverOf == meal.Date && other.Kind == meal.Kind);
	#endregion
}
