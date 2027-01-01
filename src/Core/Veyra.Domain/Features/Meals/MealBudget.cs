namespace Veyra.Domain.Features.Meals;

using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Estimates what meals cost from ingredient prices, and admits when a price is missing.
/// </summary>
public static class MealBudget
{
	#region Public Methods
	/// <summary>
	/// Estimates the cost of a week.
	/// </summary>
	/// <param name="input">The planning input with its prices.</param>
	/// <param name="meals">The meals.</param>
	/// <returns>The cost, or null when any price or recipe is unknown.</returns>
	public static decimal? Estimate(PlannerInput input, IReadOnlyList<PlannedMeal> meals)
	{
		ArgumentNullException.ThrowIfNull(input);
		ArgumentNullException.ThrowIfNull(meals);
		if (input.Prices.Count == 0)
		{
			return null;
		}

		decimal? total = 0;
		foreach (var meal in meals.Where(meal => meal.CookedServings > 0))
		{
			var recipe = input.Recipes.FirstOrDefault(candidate => candidate.Id == meal.RecipeId && candidate.Version == meal.RecipeVersion);
			total += recipe is null ? null : Cost(recipe.Content, ResolvedRecipe.From(recipe.Content, input.Rules, input.Ingredients).Lines, meal.CookedServings, input);
		}

		return total;
	}
	#endregion

	#region Internal Methods
	/// <summary>
	/// Estimates the cost of cooking a number of servings.
	/// </summary>
	/// <param name="content">The recipe.</param>
	/// <param name="lines">The lines used.</param>
	/// <param name="servings">The servings cooked.</param>
	/// <param name="input">The planning input.</param>
	/// <returns>The cost, or null when a price is missing.</returns>
	internal static decimal? Cost(RecipeContent content, IReadOnlyList<RecipeLine> lines, int servings, PlannerInput input)
	{
		decimal total = 0;
		foreach (var line in lines)
		{
			var amount = input.Ingredients.GetValueOrDefault(line.IngredientId)?.ToBaseAmount(line.Quantity, line.Unit);
			if (amount is null || !input.Prices.TryGetValue(line.IngredientId, out var price))
			{
				return null;
			}

			total += amount.Value / 100m * price;
		}

		return total * servings / content.Servings;
	}
	#endregion
}
