namespace Veyra.Domain.Tests.Features.Meals;

using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Builds a small catalogue and planner inputs for the planner tests.
/// </summary>
internal static class MealExamples
{
	#region Static Instances
	/// <summary>
	/// The Monday of the week the examples plan.
	/// </summary>
	public static readonly DateOnly Monday = new(2027, 1, 4);

	/// <summary>
	/// Milk, an allergen carrier.
	/// </summary>
	public static readonly Guid Milk = new("10000000-0000-0000-0000-000000000001");

	/// <summary>
	/// A drink without allergens that can replace milk.
	/// </summary>
	public static readonly Guid RiceDrink = new("10000000-0000-0000-0000-000000000002");

	/// <summary>
	/// Peanuts.
	/// </summary>
	public static readonly Guid Peanut = new("10000000-0000-0000-0000-000000000003");

	/// <summary>
	/// Rice.
	/// </summary>
	public static readonly Guid Rice = new("10000000-0000-0000-0000-000000000004");

	/// <summary>
	/// Lentils.
	/// </summary>
	public static readonly Guid Lentils = new("10000000-0000-0000-0000-000000000005");

	/// <summary>
	/// The published ingredients the example recipes use, by identifier.
	/// </summary>
	public static readonly IReadOnlyDictionary<Guid, IngredientDetails> Ingredients = new Dictionary<Guid, IngredientDetails>
	{
		[Milk] = Ingredient("Milk", Allergen.Milk),
		[RiceDrink] = Ingredient("Rice drink"),
		[Peanut] = Ingredient("Peanut", Allergen.Peanuts),
		[Rice] = Ingredient("Rice"),
		[Lentils] = Ingredient("Lentils"),
	};

	/// <summary>
	/// Recipes that need milk, peanuts or neither.
	/// </summary>
	public static readonly IReadOnlyList<PlannerRecipe> Recipes =
	[
		Recipe(1, [Line(Rice), Line(Milk, substitute: RiceDrink)]),
		Recipe(2, [Line(Rice), Line(Peanut)]),
		Recipe(3, [Line(Lentils), Line(Peanut, isOptional: true)]),
		Recipe(4, [Line(Lentils), Line(Rice)]),
		Recipe(5, [Line(Milk), Line(Rice)]),
		Recipe(6, [Line(Lentils)]),
		Recipe(7, [Line(Rice)]),
		Recipe(8, [Line(Lentils), Line(Milk, isOptional: true)]),
	];
	#endregion

	#region Public Methods
	/// <summary>
	/// Builds an ingredient.
	/// </summary>
	/// <param name="name">The name.</param>
	/// <param name="allergens">Its allergens.</param>
	/// <returns>The details.</returns>
	public static IngredientDetails Ingredient(string name, params Allergen[] allergens) => new(
		new LocalizedText(name),
		new Nutrients(200, 8, 30, 2, 4, 1, 3, 0.1m),
		allergens,
		[DietTag.Vegetarian],
		[],
		[],
		MeasureUnit.Gram,
		null,
		7,
		Aisle.Pantry,
		false,
		null);

	/// <summary>
	/// Builds a line of 200 grams.
	/// </summary>
	/// <param name="ingredientId">The ingredient.</param>
	/// <param name="isOptional">Whether it can be left out.</param>
	/// <param name="substitute">An ingredient that can take its place.</param>
	/// <returns>The line.</returns>
	public static RecipeLine Line(Guid ingredientId, bool isOptional = false, Guid? substitute = null) =>
		new(ingredientId, 200, MeasureUnit.Gram, isOptional, substitute is { } other ? [other] : []);

	/// <summary>
	/// Builds a lunch and dinner recipe that keeps two days.
	/// </summary>
	/// <param name="number">Makes the identifier.</param>
	/// <param name="lines">The lines.</param>
	/// <param name="storageDays">Days in the refrigerator.</param>
	/// <param name="minutes">Minutes at the stove.</param>
	/// <returns>The recipe.</returns>
	public static PlannerRecipe Recipe(int number, IReadOnlyList<RecipeLine> lines, int storageDays = 2, int minutes = 20) => new(
		new Guid($"20000000-0000-0000-0000-{number:D12}"),
		1,
		true,
		new RecipeContent(
			new LocalizedText($"Recipe {number}"),
			Cuisine.Other,
			2,
			[MealKind.Lunch, MealKind.Dinner],
			lines,
			[],
			[Equipment.Hob],
			minutes,
			0,
			15,
			5,
			[new StorageRule(StorageKind.Refrigerated, storageDays)]));

	/// <summary>
	/// Builds rules.
	/// </summary>
	/// <param name="allergies">Allergens never used.</param>
	/// <returns>The rules.</returns>
	public static DietaryRules Rules(params Allergen[] allergies) => new(allergies, [], [], [], GuidanceExclusions.None);

	/// <summary>
	/// Builds a planner input for lunch and dinner.
	/// </summary>
	/// <param name="rules">The rules.</param>
	/// <param name="seed">The seed.</param>
	/// <param name="batch">Whether batch cooking is on.</param>
	/// <param name="recipes">The recipes.</param>
	/// <returns>The input.</returns>
	public static PlannerInput Input(DietaryRules rules, int seed = 1, bool batch = false, IReadOnlyList<PlannerRecipe>? recipes = null) => new(
		Monday,
		MealPreferenceDetails.Default with { MealKinds = [MealKind.Lunch, MealKind.Dinner], Servings = 2, RepetitionLimit = 7, BatchCooking = batch },
		rules,
		recipes ?? Recipes,
		Ingredients,
		new DailyNutritionGoal(2000, 80),
		new Dictionary<Guid, decimal>(),
		new Dictionary<Guid, decimal>(),
		seed,
		[]);

	/// <summary>
	/// Lists the ingredients a planned meal really uses.
	/// </summary>
	/// <param name="input">The input.</param>
	/// <param name="meal">The meal.</param>
	/// <returns>The identifiers.</returns>
	public static IEnumerable<Guid> UsedBy(PlannerInput input, PlannedMeal meal)
	{
		var content = input.Recipes.Single(recipe => recipe.Id == meal.RecipeId).Content;
		return content.Lines
			.Where(line => !meal.OmittedIngredientIds.Contains(line.IngredientId))
			.Select(line => meal.Substitutions.FirstOrDefault(change => change.IngredientId == line.IngredientId)?.ReplacementId ?? line.IngredientId);
	}
	#endregion
}
