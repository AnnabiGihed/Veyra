namespace Veyra.Domain.Tests.Features.Meals;

using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the safety and repeatability of the planner.
/// </summary>
public sealed class MealPlannerTests
{
	#region Constants
	/// <summary>
	/// How many seeds the properties are checked over.
	/// </summary>
	private const int Seeds = 200;
	#endregion

	#region Safety Tests
	/// <summary>
	/// An allergen never appears in a plan, leftover, substitution or alternative, whatever the seed.
	/// </summary>
	[Fact]
	public void Plan_ManySeedsWithAllergies_NeverUsesAnAllergen()
	{
		for (var seed = 0; seed < Seeds; seed++)
		{
			var input = MealExamples.Input(MealExamples.Rules(Allergen.Milk, Allergen.Peanuts), seed, batch: seed % 2 == 0);
			var plan = MealPlanner.Plan(input);
			var others = plan.SelectMany(meal => MealPlanner.Alternatives(input with { Kept = plan }, meal.Date, meal.Kind));

			Assert.All(plan.Concat(others).Where(meal => meal.State == SlotState.Planned), meal =>
				Assert.DoesNotContain(MealExamples.UsedBy(input, meal), id => id == MealExamples.Milk || id == MealExamples.Peanut));
		}
	}

	/// <summary>
	/// A new allergy releases a locked meal, because safety comes before the lock.
	/// </summary>
	[Fact]
	public void Plan_LockedMealBecomesUnsafe_ReplacesItAndSaysSo()
	{
		var input = MealExamples.Input(MealExamples.Rules(), recipes: [MealExamples.Recipes[1], MealExamples.Recipes[3]]);
		var withPeanut = MealPlanner.Plan(input).First(meal => meal.RecipeId == MealExamples.Recipes[1].Id);

		var replanned = MealPlanner.Plan(input with
		{
			Rules = MealExamples.Rules(Allergen.Peanuts),
			Kept = [withPeanut with { IsLocked = true }],
		});

		var meal = replanned.Single(other => other.Date == withPeanut.Date && other.Kind == withPeanut.Kind);
		Assert.Equal(MealExamples.Recipes[3].Id, meal.RecipeId);
		Assert.Contains(SlotReason.LockReleased, meal.Reasons);
	}

	/// <summary>
	/// A meal nothing can fill names the constraint.
	/// </summary>
	[Fact]
	public void Plan_OnlyUnsafeRecipes_MarksMealsInfeasibleWithAllergen()
	{
		var input = MealExamples.Input(MealExamples.Rules(Allergen.Peanuts), recipes: [MealExamples.Recipes[1]]);

		var plan = MealPlanner.Plan(input);

		Assert.All(plan, meal => Assert.Equal((SlotState.Infeasible, MealConstraint.Allergen), (meal.State, meal.BlockedBy)));
	}
	#endregion

	#region Planning Tests
	/// <summary>
	/// The same input gives the same plan.
	/// </summary>
	[Fact]
	public void Plan_SameInput_GivesSamePlan()
	{
		var first = MealPlanner.Plan(MealExamples.Input(MealExamples.Rules(), seed: 42));
		var second = MealPlanner.Plan(MealExamples.Input(MealExamples.Rules(), seed: 42));

		Assert.Equal(first.Select(meal => meal.RecipeId), second.Select(meal => meal.RecipeId));
		Assert.Equal(14, first.Count);
	}

	/// <summary>
	/// A locked meal stays through a plan with another seed.
	/// </summary>
	[Fact]
	public void Plan_LockedMeal_Survives()
	{
		var input = MealExamples.Input(MealExamples.Rules());
		var locked = MealPlanner.Plan(input)[5] with { IsLocked = true };

		var replanned = MealPlanner.Plan(input with { Seed = 99, Kept = [locked] });

		var meal = replanned.Single(other => other.Date == locked.Date && other.Kind == locked.Kind);
		Assert.Equal((locked.RecipeId, true), (meal.RecipeId, meal.IsLocked));
	}

	/// <summary>
	/// No recipe is planned more often than allowed.
	/// </summary>
	[Fact]
	public void Plan_RepetitionLimit_IsRespected()
	{
		var input = MealExamples.Input(MealExamples.Rules());
		input = input with { Preferences = input.Preferences with { RepetitionLimit = 2 } };

		var plan = MealPlanner.Plan(input);

		Assert.All(plan.Where(meal => meal.RecipeId is not null).GroupBy(meal => meal.RecipeId), uses => Assert.InRange(uses.Count(), 1, 2));
	}

	/// <summary>
	/// Leftovers and dishes cooked ahead are never older than their storage rule allows.
	/// </summary>
	[Fact]
	public void Plan_BatchCooking_RespectsStorageDays()
	{
		var input = MealExamples.Input(MealExamples.Rules(), batch: true);
		input = input with { Preferences = input.Preferences with { BatchWeekday = DayOfWeek.Monday } };

		var plan = MealPlanner.Plan(input);

		Assert.Contains(plan, meal => meal.LeftoverOf is not null);
		Assert.All(plan.Where(meal => meal.CookedOn is not null), meal => Assert.InRange(meal.Date.DayNumber - meal.CookedOn!.Value.DayNumber, 0, 2)); // Filtered to cooked meals.
		var cooked = plan.First(meal => plan.Any(other => other.LeftoverOf == meal.Date && other.Kind == meal.Kind));
		Assert.Equal(4, cooked.CookedServings);
		var session = Assert.Single(BatchSession.From(plan, input.Recipes));
		Assert.Equal(15, session.PassiveMinutes);
	}

	/// <summary>
	/// A meal eaten out every week is not planned.
	/// </summary>
	[Fact]
	public void Plan_EatingOut_LeavesTheMealOpen()
	{
		var input = MealExamples.Input(MealExamples.Rules());
		input = input with { Preferences = input.Preferences with { EatingOut = [new EatingOutSlot(DayOfWeek.Friday, MealKind.Dinner)] } };

		var plan = MealPlanner.Plan(input);

		var friday = plan.Single(meal => meal.Date.DayOfWeek == DayOfWeek.Friday && meal.Kind == MealKind.Dinner);
		Assert.Equal((SlotState.EatingOut, (Guid?)null), (friday.State, friday.RecipeId));
	}

	/// <summary>
	/// Without time at the stove nothing is feasible.
	/// </summary>
	[Fact]
	public void Plan_NoCookingTime_BlocksOnTime()
	{
		var input = MealExamples.Input(MealExamples.Rules());
		input = input with { Preferences = input.Preferences with { MaxPrepMinutesWeekday = 10, MaxPrepMinutesWeekend = 10 } };

		var plan = MealPlanner.Plan(input);

		Assert.All(plan, meal => Assert.Equal(MealConstraint.Time, meal.BlockedBy));
	}
	#endregion
}
