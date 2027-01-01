namespace Veyra.Application.Features.Meals;

using System.Globalization;
using Veyra.Application.Features.Catalog;
using Veyra.Application.Features.Shopping;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Meals;
using Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Turns the slots of the meal plans in force into ingredient needs.
/// </summary>
/// <param name="plans">The meal plans.</param>
/// <param name="recipes">The recipes.</param>
public sealed class MealDemandReader(IMealPlanRepository plans, IRecipeRepository recipes) : IMealDemandReader
{
	#region Constants
	/// <summary>
	/// The number of days in one planning week.
	/// </summary>
	private const int DaysPerWeek = 7;
	#endregion

	#region IMealDemandReader Implementation
	/// <inheritdoc />
	public async Task<MealDemand> ReadAsync(AccountId accountId, DateOnly first, DateOnly last, CancellationToken cancellationToken)
	{
		var monday = first.AddDays(-(((int)first.DayOfWeek + DaysPerWeek - 1) % DaysPerWeek));
		var active = await plans.ListActiveFromAsync(accountId, monday, cancellationToken).ConfigureAwait(false);
		var all = await recipes.ListForAsync(accountId, cancellationToken).ConfigureAwait(false);
		var contents = all.SelectMany(recipe => recipe.Versions.Select(version => (Key: (recipe.Id.Value, version.Number), version.Content)))
			.ToDictionary(entry => entry.Key, entry => entry.Content);
		List<DemandEntry> entries = [];
		List<string> marks = [];
		foreach (var plan in active.OrderBy(plan => plan.Monday))
		{
			var needed = plan.Meals().Where(meal => IsCookedWithin(meal, first, last)).ToList();
			if (needed.Count == 0)
			{
				continue;
			}

			marks.Add(string.Create(CultureInfo.InvariantCulture, $"{plan.Monday:yyyy-MM-dd}:{plan.Revision}"));
			foreach (var meal in needed)
			{
				if (meal.RecipeId is { } recipeId && contents.TryGetValue((recipeId, meal.RecipeVersion), out var content))
				{
					entries.AddRange(Needs(meal, content));
				}
			}
		}

		return new MealDemand(string.Join(';', marks), entries);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks whether a meal is cooked in the window.
	/// </summary>
	/// <param name="meal">The meal.</param>
	/// <param name="first">The first day.</param>
	/// <param name="last">The last day.</param>
	/// <returns><see langword="true"/> for a planned dish cooked in the window.</returns>
	private static bool IsCookedWithin(PlannedMeal meal, DateOnly first, DateOnly last)
	{
		var cookedOn = meal.CookedOn ?? meal.Date;
		return meal.State == SlotState.Planned && meal.CookedServings > 0 && cookedOn >= first && cookedOn <= last;
	}

	/// <summary>
	/// Gives the needs of one cooked meal.
	/// </summary>
	/// <param name="meal">The meal.</param>
	/// <param name="content">The recipe.</param>
	/// <returns>The needs, scaled to the servings cooked.</returns>
	private static IEnumerable<DemandEntry> Needs(PlannedMeal meal, RecipeContent content) =>
		meal.LinesUsed(content).Select(line => new DemandEntry(
			line.IngredientId,
			line.Quantity * meal.CookedServings / content.Servings,
			UnitConverter.From(line.Unit),
			meal.CookedOn ?? meal.Date,
			line.SubstituteIds));
	#endregion
}
