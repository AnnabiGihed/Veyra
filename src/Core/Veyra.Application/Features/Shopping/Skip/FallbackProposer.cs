namespace Veyra.Application.Features.Shopping.Skip;

using Veyra.Application.Features.Meals;
using Veyra.Application.Features.Pantry;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Meals;
using Veyra.Domain.Features.Pantry;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Proposes meals from the pantry for the days of a skipped trip.
/// </summary>
/// <param name="reader">The planner inputs.</param>
/// <param name="plans">The meal plans.</param>
/// <param name="pantry">The pantry.</param>
/// <param name="featureGate">The feature switches.</param>
/// <param name="calendar">The date of the person.</param>
public sealed class FallbackProposer(
	MealInputReader reader,
	IMealPlanRepository plans,
	IPantryRepository pantry,
	IFeatureGate featureGate,
	AccountCalendar calendar)
{
	#region Constants
	/// <summary>
	/// The step from one planned week to the next, in days.
	/// </summary>
	private const int DaysPerWeek = 7;

	/// <summary>
	/// The most days proposed, counted from the first day, however long the skipped list runs.
	/// </summary>
	private const int MaximumDays = 14;
	#endregion

	#region Public Methods
	/// <summary>
	/// Proposes meals from pantry stock, from today or the start of the list up to its last day.
	/// </summary>
	/// <param name="accountId">The person whose meal plans and pantry are read.</param>
	/// <param name="list">The skipped list.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>
	/// The proposed meals with what is planned now for the same day and kind; nothing is saved. Empty when meals or the
	/// pantry are off.
	/// </returns>
	public async Task<IReadOnlyList<FallbackMealView>> ProposeAsync(AccountId accountId, ShoppingList list, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(list);
		var meals = await featureGate.EnsureActiveAsync(accountId, VeyraFeature.Meals, cancellationToken).ConfigureAwait(false);
		var stored = await featureGate.EnsureActiveAsync(accountId, VeyraFeature.Pantry, cancellationToken).ConfigureAwait(false);
		if (meals.IsFailure || stored.IsFailure)
		{
			return [];
		}

		var today = await calendar.TodayAsync(accountId, cancellationToken).ConfigureAwait(false);
		var first = today > list.From ? today : list.From;
		var limit = first.AddDays(MaximumDays - 1);
		var last = list.To < limit ? list.To : limit;
		var items = await pantry.ListAllAsync(accountId, cancellationToken).ConfigureAwait(false);
		var stock = new PantryStock(items.Where(item => item.IngredientId is not null)
			.Select(item => new StockLot(item.IngredientId!.Value, item.Quantity, item.Unit, item.ExpiresOn))); // The filter keeps ingredients only.
		List<FallbackMealView> proposals = [];
		for (var monday = MondayOf(first); monday <= last; monday = monday.AddDays(DaysPerWeek))
		{
			var week = await ProposeWeekAsync(accountId, monday, stock, (first, last), cancellationToken).ConfigureAwait(false);
			proposals.AddRange(week);
		}

		return proposals;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Gives the Monday of a date.
	/// </summary>
	/// <param name="date">The date.</param>
	/// <returns>The Monday.</returns>
	private static DateOnly MondayOf(DateOnly date) => date.AddDays(-(((int)date.DayOfWeek + DaysPerWeek - 1) % DaysPerWeek));

	/// <summary>
	/// Proposes the meals of one week.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="monday">The week.</param>
	/// <param name="stock">The stock, shared over the weeks.</param>
	/// <param name="window">The first and last day wanted.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The proposals of the week.</returns>
	private async Task<IReadOnlyList<FallbackMealView>> ProposeWeekAsync(
		AccountId accountId,
		DateOnly monday,
		PantryStock stock,
		(DateOnly First, DateOnly Last) window,
		CancellationToken cancellationToken)
	{
		var inputs = await reader.ReadAsync(accountId, monday, [], 0, cancellationToken).ConfigureAwait(false);
		if (inputs.IsFailure)
		{
			return [];
		}

		var week = await plans.ListWeekAsync(accountId, monday, cancellationToken).ConfigureAwait(false);
		var current = week.FirstOrDefault(plan => plan.Status == MealPlanStatus.Active)?.Meals() ?? [];
		string? Name(Guid? recipeId) => inputs.Value.Input.Recipes.FirstOrDefault(recipe => recipe.Id == recipeId)?.Content.Name.For(inputs.Value.Language);
		return
		[
			.. PantryFallback.Propose(inputs.Value.Input, stock, window.First, window.Last).Select(meal =>
			{
				var planned = current.FirstOrDefault(other => other.Date == meal.Date && other.Kind == meal.Kind)?.RecipeId;
				return new FallbackMealView(meal.Date, meal.Kind, planned, Name(planned), meal.RecipeId, Name(meal.RecipeId));
			}),
		];
	}
	#endregion
}
