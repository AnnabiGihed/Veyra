namespace Veyra.Domain.Features.Meals;

using Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Proposes meals that the stored food alone can supply, for a trip that did not happen.
/// </summary>
public static class PantryFallback
{
	#region Public Methods
	/// <summary>
	/// Plans the open days of one week from recipes the stock covers, then gives each meal its share of the stock.
	/// </summary>
	/// <param name="input">The planner input of the week.</param>
	/// <param name="stock">The stored quantities, shared by all meals.</param>
	/// <param name="first">The first day to propose.</param>
	/// <param name="last">The last day to propose.</param>
	/// <returns>The meals of the days; a meal the stock cannot cover is infeasible.</returns>
	public static IReadOnlyList<PlannedMeal> Propose(PlannerInput input, PantryStock stock, DateOnly first, DateOnly last)
	{
		ArgumentNullException.ThrowIfNull(input);
		ArgumentNullException.ThrowIfNull(stock);
		var servings = input.Preferences.Servings;
		var covered = input.Recipes.Where(recipe => recipe.IsOffered && IsCovered(input, recipe, servings, stock)).ToList();
		var planned = MealPlanner.Plan(input with { Recipes = covered, Kept = [], FirstOpenDate = first });
		List<PlannedMeal> meals = [];
		foreach (var meal in planned.Where(meal => meal.Date >= first && meal.Date <= last).OrderBy(meal => meal.Date).ThenBy(meal => meal.Kind))
		{
			var recipe = covered.Find(candidate => candidate.Id == meal.RecipeId);
			meals.Add(recipe is null || meal.CookedServings == 0 || TryUse(input, meal, recipe, stock)
				? meal
				: PlannedMeal.Without(meal.Date, meal.Kind, SlotState.Infeasible));
		}

		return meals;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks whether the whole stock can cook a recipe once, without taking anything.
	/// </summary>
	/// <param name="input">The planner input.</param>
	/// <param name="recipe">The recipe.</param>
	/// <param name="servings">The servings cooked.</param>
	/// <param name="stock">The stock.</param>
	/// <returns><see langword="true"/> when every required ingredient is there.</returns>
	private static bool IsCovered(PlannerInput input, PlannerRecipe recipe, int servings, PantryStock stock)
	{
		var trial = stock.Copy();
		var resolved = ResolvedRecipe.From(recipe.Content, input.Rules, input.Ingredients);
		return resolved.BlockedBy is null && resolved.Lines.All(line => line.IsOptional || TryTake(input, recipe, line, servings, input.Monday, trial));
	}

	/// <summary>
	/// Takes the ingredients of a planned meal from the stock, all or nothing.
	/// </summary>
	/// <param name="input">The planner input.</param>
	/// <param name="meal">The meal.</param>
	/// <param name="recipe">The recipe.</param>
	/// <param name="stock">The stock.</param>
	/// <returns><see langword="true"/> when the stock covered it.</returns>
	private static bool TryUse(PlannerInput input, PlannedMeal meal, PlannerRecipe recipe, PantryStock stock)
	{
		var lines = meal.LinesUsed(recipe.Content).Where(line => !line.IsOptional).ToList();
		var trial = stock.Copy();
		var cookedOn = meal.CookedOn ?? meal.Date;
		if (!lines.TrueForAll(line => TryTake(input, recipe, line, meal.CookedServings, cookedOn, trial)))
		{
			return false;
		}

		lines.ForEach(line => TryTake(input, recipe, line, meal.CookedServings, cookedOn, stock));
		return true;
	}

	/// <summary>
	/// Takes one recipe line from the stock.
	/// </summary>
	/// <param name="input">The planner input.</param>
	/// <param name="recipe">The recipe.</param>
	/// <param name="line">The line.</param>
	/// <param name="servings">The servings cooked.</param>
	/// <param name="useOn">The day of use.</param>
	/// <param name="stock">The stock.</param>
	/// <returns><see langword="true"/> when the whole amount was there.</returns>
	private static bool TryTake(PlannerInput input, PlannerRecipe recipe, Catalog.RecipeLine line, int servings, DateOnly useOn, PantryStock stock)
	{
		var needed = line.Quantity * servings / recipe.Content.Servings;
		var weight = input.Ingredients.GetValueOrDefault(line.IngredientId)?.GramsPerPiece;
		return stock.Take(line.IngredientId, needed, UnitConverter.From(line.Unit), useOn, weight) >= needed;
	}
	#endregion
}
