namespace Veyra.Application.Tests.Features.Meals;

using Veyra.Application.Features.Health;
using Veyra.Application.Features.Meals;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Health;
using Veyra.Domain.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies when a stored meal no longer meets the current rules.
/// </summary>
public sealed class MealSuitabilityTests
{
	#region Static Instances
	/// <summary>
	/// The ingredient of the recipe.
	/// </summary>
	private static readonly Guid Peanut = Guid.CreateVersion7();

	/// <summary>
	/// Its substitute.
	/// </summary>
	private static readonly Guid Seed = Guid.CreateVersion7();

	/// <summary>
	/// The identifier of the recipe the planned slot uses.
	/// </summary>
	private static readonly Guid RecipeId = Guid.CreateVersion7();
	#endregion

	#region Suitability Tests
	/// <summary>
	/// A meal that uses a substitute stays suitable while the replaced ingredient is excluded or allowed again.
	/// </summary>
	/// <param name="isAllergic">Whether the person is still allergic.</param>
	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public void IsSuitable_Substituted_JudgesTheIngredientUsed(bool isAllergic)
	{
		var meal = Meal([new IngredientSubstitution(Peanut, Seed)]);

		Assert.True(MealPlanComposer.IsSuitable(meal, Inputs(isAllergic ? [Allergen.Peanuts] : [])));
	}

	/// <summary>
	/// A new allergy against an ingredient in use makes the meal unsuitable.
	/// </summary>
	[Fact]
	public void IsSuitable_NewAllergy_IsFalse() =>
		Assert.False(MealPlanComposer.IsSuitable(Meal([]), Inputs([Allergen.Peanuts])));

	/// <summary>
	/// Verifies that an earlier version of a recipe that is still published stays valid and a withdrawn recipe does not.
	/// </summary>
	[Fact]
	public void ProblemOf_Version_DependsOnWithdrawalOnly()
	{
		var inputs = Inputs([]);
		var first = inputs.Input.Recipes.Single();

		var superseded = inputs with { Input = inputs.Input with { Recipes = [first, first with { Version = 2 }] } };
		var withdrawn = inputs with { Input = inputs.Input with { Recipes = [first with { IsWithdrawn = true }] } };

		Assert.Null(MealPlanComposer.ProblemOf(Meal([]), superseded));
		Assert.Equal(MealConstraint.Withdrawn, MealPlanComposer.ProblemOf(Meal([]), withdrawn));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds a planned dinner.
	/// </summary>
	/// <param name="substitutions">The replacements.</param>
	/// <returns>The meal.</returns>
	private static PlannedMeal Meal(IReadOnlyList<IngredientSubstitution> substitutions) =>
		new(new DateOnly(2027, 1, 4), MealKind.Dinner, SlotState.Planned, RecipeId, 1, 1, 1, false, null, null, [], substitutions, [], null);

	/// <summary>
	/// Builds inputs with the recipe and both ingredients.
	/// </summary>
	/// <param name="allergies">The allergies.</param>
	/// <returns>The inputs.</returns>
	private static MealInputs Inputs(IReadOnlyList<Allergen> allergies)
	{
		static IngredientDetails Ingredient(string name, params Allergen[] allergens) =>
			new(new LocalizedText(name), Nutrients.Zero, allergens, [], [], [], MeasureUnit.Gram, null, null, Aisle.Pantry, false, null);
		var content = new RecipeContent(
			new LocalizedText("Sauce"),
			Cuisine.Other,
			1,
			[MealKind.Dinner],
			[new RecipeLine(Peanut, 10, MeasureUnit.Gram, false, [Seed])],
			[],
			[],
			0,
			0,
			0,
			0,
			[]);
		var input = new PlannerInput(
			new DateOnly(2027, 1, 4),
			MealPreferenceDetails.Default,
			new DietaryRules(allergies, [], [], [], GuidanceExclusions.None),
			[new PlannerRecipe(RecipeId, 1, true, content)],
			new Dictionary<Guid, IngredientDetails> { [Peanut] = Ingredient("Peanut", Allergen.Peanuts), [Seed] = Ingredient("Seed") },
			DailyNutritionGoal.None,
			new Dictionary<Guid, decimal>(),
			new Dictionary<Guid, decimal>(),
			0,
			[]);
		return new MealInputs(input, string.Empty, new ApplicablePolicy(HealthPolicy.Draft, false), AppLanguage.English, new DateOnly(2027, 1, 4));
	}
	#endregion
}
