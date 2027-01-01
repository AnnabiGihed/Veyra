namespace Veyra.Domain.Tests.Features.Meals;

using Veyra.Domain.Features.Meals;
using Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the meals proposed from stored food, and that past days are left alone.
/// </summary>
public sealed class PantryFallbackTests
{
	#region Tests
	/// <summary>
	/// Without stored food no meal can be proposed.
	/// </summary>
	[Fact]
	public void Propose_EmptyPantry_IsInfeasible()
	{
		var input = MealExamples.Input(MealExamples.Rules());

		var meals = PantryFallback.Propose(input, new PantryStock([]), MealExamples.Monday, MealExamples.Monday);

		Assert.All(meals, meal => Assert.Equal(SlotState.Infeasible, meal.State));
	}

	/// <summary>
	/// Planned meals never use more than is stored.
	/// </summary>
	[Fact]
	public void Propose_LimitedStock_UsesOnlyWhatIsThere()
	{
		var input = MealExamples.Input(MealExamples.Rules());
		var stock = new PantryStock([new(MealExamples.Rice, 1, QuantityUnit.Gram, null)]);

		var meals = PantryFallback.Propose(input, stock, MealExamples.Monday, MealExamples.Monday.AddDays(6));

		Assert.DoesNotContain(meals, meal => meal.State == SlotState.Planned && meal.CookedServings > 0);
	}

	/// <summary>
	/// Planning again during the week leaves earlier days as they were.
	/// </summary>
	[Fact]
	public void Plan_FirstOpenDate_KeepsEarlierDays()
	{
		var input = MealExamples.Input(MealExamples.Rules());
		var kept = MealPlanner.Plan(input);
		var open = MealExamples.Monday.AddDays(3);

		var again = MealPlanner.Plan(input with { Seed = 99, Kept = kept, FirstOpenDate = open });

		Assert.Equal(
			kept.Where(meal => meal.Date < open).Select(meal => (meal.Date, meal.Kind, meal.RecipeId)),
			again.Where(meal => meal.Date < open).Select(meal => (meal.Date, meal.Kind, meal.RecipeId)));
	}
	#endregion
}
