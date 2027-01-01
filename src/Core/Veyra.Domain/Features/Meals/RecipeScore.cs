namespace Veyra.Domain.Features.Meals;

using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Ranks safe recipes for a meal; a lower score is better. These weights only order choices and are no health
///               limits.
/// </summary>
/// <param name="input">The planning input.</param>
internal sealed class RecipeScore(PlannerInput input)
{
	#region Constants
	/// <summary>
	/// How much a protein shortfall counts against an energy miss.
	/// </summary>
	private const decimal ProteinWeight = 0.5m;

	/// <summary>
	/// The cost of a cooking tradition that was not asked for.
	/// </summary>
	private const decimal CuisineWeight = 0.5m;

	/// <summary>
	/// The reward for ingredients already in the week.
	/// </summary>
	private const decimal ReuseWeight = 0.2m;

	/// <summary>
	/// The reward for ingredients in stock.
	/// </summary>
	private const decimal PantryWeight = 0.3m;

	/// <summary>
	/// The spread of the seeded variation.
	/// </summary>
	private const decimal VariationWeight = 0.25m;

	/// <summary>
	/// The buckets of the seeded variation.
	/// </summary>
	private const uint VariationSteps = 1000;

	/// <summary>
	/// The offset of the FNV-1a hash.
	/// </summary>
	private const uint HashOffset = 2166136261;

	/// <summary>
	/// The prime of the FNV-1a hash.
	/// </summary>
	private const uint HashPrime = 16777619;
	#endregion

	#region Internal Methods
	/// <summary>
	/// Scores a recipe for one meal.
	/// </summary>
	/// <param name="recipe">The recipe.</param>
	/// <param name="resolved">Its lines under the rules.</param>
	/// <param name="date">The day.</param>
	/// <param name="kind">The meal.</param>
	/// <param name="uses">How often it is in the week already.</param>
	/// <param name="planned">The meals planned so far.</param>
	/// <returns>The score.</returns>
	internal decimal Of(PlannerRecipe recipe, ResolvedRecipe resolved, DateOnly date, MealKind kind, int uses, IReadOnlyList<PlannedMeal> planned)
	{
		var nutrients = recipe.Content.PerServing(resolved.Lines, input.Ingredients);
		var cuisine = input.Preferences.Cuisines.Count > 0 && !input.Preferences.Cuisines.Contains(recipe.Content.Cuisine) ? CuisineWeight : 0;
		return NutritionMiss(nutrients, kind)
			+ cuisine
			+ uses
			+ BudgetExcess(recipe, resolved)
			- (ReuseWeight * ShareUsed(resolved, planned))
			- (PantryWeight * ShareInStock(resolved))
			+ (VariationWeight * Variation(recipe.Id, date, kind));
	}

	/// <summary>
	/// Names the soft reasons that speak for a recipe.
	/// </summary>
	/// <param name="recipe">The recipe.</param>
	/// <param name="resolved">Its lines under the rules.</param>
	/// <param name="planned">The meals planned so far.</param>
	/// <returns>The reasons.</returns>
	internal IEnumerable<SlotReason> Reasons(PlannerRecipe recipe, ResolvedRecipe resolved, IReadOnlyList<PlannedMeal> planned)
	{
		if (resolved.Substitutions.Count > 0)
		{
			yield return SlotReason.Substituted;
		}

		if (resolved.OmittedIngredientIds.Count > 0)
		{
			yield return SlotReason.OptionalOmitted;
		}

		if (input.Preferences.Cuisines.Contains(recipe.Content.Cuisine))
		{
			yield return SlotReason.PreferredCuisine;
		}

		if (ShareInStock(resolved) > 0)
		{
			yield return SlotReason.UsesPantry;
		}

		if (ShareUsed(resolved, planned) > 0)
		{
			yield return SlotReason.ReusesIngredients;
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Weighs how much of a day a meal usually is.
	/// </summary>
	/// <param name="kind">The meal.</param>
	/// <returns>The share.</returns>
	private static decimal ShareOfDay(MealKind kind) => kind switch
	{
		MealKind.Breakfast => 0.25m,
		MealKind.Snack => 0.05m,
		_ => 0.35m,
	};

	/// <summary>
	/// Measures how far one serving is from the share of the daily goal.
	/// </summary>
	/// <param name="nutrients">The values of one serving.</param>
	/// <param name="kind">The meal.</param>
	/// <returns>Zero for a match, larger when further off.</returns>
	private decimal NutritionMiss(Nutrients nutrients, MealKind kind)
	{
		var share = ShareOfDay(kind) / input.Preferences.MealKinds.Distinct().Sum(ShareOfDay);
		var energy = input.Goal.Kcal is { } kcal and > 0 ? Math.Abs(nutrients.Kcal - (kcal * share)) / (kcal * share) : 0;
		var protein = input.Goal.ProteinGrams is { } grams and > 0 ? Math.Max(0, (grams * share) - nutrients.Protein) / (grams * share) : 0;
		return energy + (ProteinWeight * protein);
	}

	/// <summary>
	/// Measures how far the cost exceeds the share of the weekly budget.
	/// </summary>
	/// <param name="recipe">The recipe.</param>
	/// <param name="resolved">The lines under the rules.</param>
	/// <returns>Zero within budget or without prices.</returns>
	private decimal BudgetExcess(PlannerRecipe recipe, ResolvedRecipe resolved)
	{
		if (input.Preferences.WeeklyBudgetEur is not { } budget || MealBudget.Cost(recipe.Content, resolved.Lines, input.Preferences.Servings, input) is not { } cost)
		{
			return 0;
		}

		var perMeal = budget / (7 * input.Preferences.MealKinds.Distinct().Count());
		return Math.Max(0, (cost / perMeal) - 1);
	}

	/// <summary>
	/// Measures how many ingredients the week already uses.
	/// </summary>
	/// <param name="resolved">The lines under the rules.</param>
	/// <param name="planned">The meals planned so far.</param>
	/// <returns>A share from zero to one.</returns>
	private decimal ShareUsed(ResolvedRecipe resolved, IReadOnlyList<PlannedMeal> planned)
	{
		var used = planned.Where(meal => meal.RecipeId is not null)
			.SelectMany(meal => input.Recipes.Where(recipe => recipe.Id == meal.RecipeId && recipe.Version == meal.RecipeVersion))
			.SelectMany(recipe => recipe.Content.Lines.Select(line => line.IngredientId))
			.ToHashSet();
		return Share(resolved, line => used.Contains(line.IngredientId));
	}

	/// <summary>
	/// Measures how many ingredients are in stock.
	/// </summary>
	/// <param name="resolved">The lines under the rules.</param>
	/// <returns>A share from zero to one.</returns>
	private decimal ShareInStock(ResolvedRecipe resolved) => Share(resolved, line => input.Pantry.GetValueOrDefault(line.IngredientId) > 0);

	/// <summary>
	/// Measures the share of lines that match.
	/// </summary>
	/// <param name="resolved">The lines under the rules.</param>
	/// <param name="matches">Selects the lines to count.</param>
	/// <returns>A share from zero to one.</returns>
	private static decimal Share(ResolvedRecipe resolved, Func<RecipeLine, bool> matches) =>
		resolved.Lines.Count == 0 ? 0 : (decimal)resolved.Lines.Count(matches) / resolved.Lines.Count;

	/// <summary>
	/// A stable number between zero and one, so that another seed orders near equals differently.
	/// </summary>
	/// <param name="recipeId">The recipe.</param>
	/// <param name="date">The day.</param>
	/// <param name="kind">The meal.</param>
	/// <returns>The number.</returns>
	private decimal Variation(Guid recipeId, DateOnly date, MealKind kind)
	{
		var hash = HashOffset;
		foreach (var value in recipeId.ToByteArray().Concat(BitConverter.GetBytes(input.Seed)).Concat(BitConverter.GetBytes(date.DayNumber)).Append((byte)kind))
		{
			hash = unchecked((hash ^ value) * HashPrime);
		}

		return (decimal)(hash % VariationSteps) / VariationSteps;
	}
	#endregion
}
