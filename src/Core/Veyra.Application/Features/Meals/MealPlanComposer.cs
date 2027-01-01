namespace Veyra.Application.Features.Meals;

using Veyra.Application.Features.Catalog.Browse;
using Veyra.Domain.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Turns a stored revision into what a person reads, with warnings from the current rules.
/// </summary>
public static class MealPlanComposer
{
	#region Public Methods
	/// <summary>
	/// Shows a revision.
	/// </summary>
	/// <param name="plan">The revision.</param>
	/// <param name="inputs">The current inputs, holding every recipe version of the revision.</param>
	/// <returns>The view.</returns>
	public static MealPlanView Compose(MealPlan plan, MealInputs inputs)
	{
		ArgumentNullException.ThrowIfNull(plan);
		ArgumentNullException.ThrowIfNull(inputs);
		var meals = plan.Meals();
		var stable = plan.Slots.ToDictionary(slot => (slot.Meal.Date, slot.Meal.Kind), slot => slot.StableId);
		return new(
			plan.Id.Value,
			plan.Monday,
			plan.Revision,
			plan.Version,
			plan.Status,
			plan.PolicyVersion,
			plan.IsReviewed,
			[.. meals.Select(meal => Slot(meal, stable, inputs))],
			BatchSession.From(meals, inputs.Input.Recipes),
			MealBudget.Estimate(inputs.Input, meals),
			inputs.Input.Preferences.WeeklyBudgetEur);
	}

	/// <summary>
	/// Checks whether a planned dish still meets the current rules.
	/// </summary>
	/// <param name="meal">The meal.</param>
	/// <param name="inputs">The current inputs.</param>
	/// <returns><see langword="true"/> when the meal is not planned or every ingredient it uses still meets the rules.</returns>
	public static bool IsSuitable(PlannedMeal meal, MealInputs inputs) => ProblemOf(meal, inputs) is null;

	/// <summary>
	/// Finds why a planned meal cannot be cooked as it stands.
	/// </summary>
	/// <param name="meal">The meal.</param>
	/// <param name="inputs">The current inputs, which hold the version the meal was planned with.</param>
	/// <returns>The rule it breaks, or <see langword="null"/> when it is still suitable or not a planned meal.</returns>
	public static MealConstraint? ProblemOf(PlannedMeal meal, MealInputs inputs)
	{
		ArgumentNullException.ThrowIfNull(meal);
		ArgumentNullException.ThrowIfNull(inputs);
		if (meal.State != SlotState.Planned)
		{
			return null;
		}

		var recipe = Find(meal, inputs);
		if (recipe is null || recipe.IsWithdrawn)
		{
			return MealConstraint.Withdrawn;
		}

		return meal.LinesUsed(recipe.Content)
			.Select(line => inputs.Input.Rules.Reject(line.IngredientId, inputs.Input.Ingredients.GetValueOrDefault(line.IngredientId)))
			.FirstOrDefault(broken => broken is not null);
	}

	/// <summary>
	/// Shows one meal.
	/// </summary>
	/// <param name="meal">The meal.</param>
	/// <param name="stable">The stable identifiers by day and meal.</param>
	/// <param name="inputs">The current inputs.</param>
	/// <returns>The view.</returns>
	public static MealSlotView Slot(PlannedMeal meal, IReadOnlyDictionary<(DateOnly Date, Domain.Features.Catalog.MealKind Kind), Guid> stable, MealInputs inputs)
	{
		ArgumentNullException.ThrowIfNull(meal);
		ArgumentNullException.ThrowIfNull(stable);
		ArgumentNullException.ThrowIfNull(inputs);
		IngredientNameView Name(Guid id) =>
			new(id, inputs.Input.Ingredients.TryGetValue(id, out var found) ? found.Name.For(inputs.Language) : string.Empty);

		// A day gone by is a record; only what is still to be cooked can need another recipe.
		var problem = meal.Date < inputs.Today ? null : ProblemOf(meal, inputs);
		return new(
			stable.GetValueOrDefault((meal.Date, meal.Kind)),
			meal.Date,
			meal.Kind,
			meal.State,
			meal.RecipeId,
			meal.RecipeVersion,
			Find(meal, inputs)?.Content.Name.For(inputs.Language),
			meal.Servings,
			meal.CookedServings,
			meal.IsLocked,
			meal.LeftoverOf is { } source && stable.TryGetValue((source, meal.Kind), out var cooked) ? cooked : null,
			meal.CookedOn,
			meal.Reasons,
			[.. meal.Substitutions.Select(change => new SubstitutionView(Name(change.IngredientId), Name(change.ReplacementId)))],
			[.. meal.OmittedIngredientIds.Select(Name)],
			meal.BlockedBy,
			meal.BlockedBy is { } constraint ? SuggestionFor(constraint) : null,
			problem is not null,
			problem);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Finds the recipe version of a meal.
	/// </summary>
	/// <param name="meal">The meal.</param>
	/// <param name="inputs">The inputs.</param>
	/// <returns>The version, or null.</returns>
	private static PlannerRecipe? Find(PlannedMeal meal, MealInputs inputs) =>
		inputs.Input.Recipes.FirstOrDefault(recipe => recipe.Id == meal.RecipeId && recipe.Version == meal.RecipeVersion);

	/// <summary>
	/// Says what a person can change about a constraint; allergens are never offered for relaxing.
	/// </summary>
	/// <param name="constraint">The constraint.</param>
	/// <returns>The suggestion.</returns>
	private static string SuggestionFor(MealConstraint constraint) => constraint switch
	{
		MealConstraint.Equipment => "Add the equipment you have to your preferences.",
		MealConstraint.Time => "Allow more cooking time or switch batch cooking on.",
		MealConstraint.Allergen => "Add a recipe of your own without your allergens, or mark this meal as eaten elsewhere.",
		MealConstraint.Diet => "Add a recipe of your own that suits your diet.",
		MealConstraint.Disliked => "Remove an ingredient from your dislikes.",
		MealConstraint.Unavailable => "Mark an ingredient as available again.",
		MealConstraint.Guidance => "Add a recipe of your own that follows your professional guidance.",
		MealConstraint.Repetition => "Allow recipes to repeat more often.",
		MealConstraint.Withdrawn => "Choose another recipe for this meal.",
		_ => "Add a recipe for this meal.",
	};
	#endregion
}
