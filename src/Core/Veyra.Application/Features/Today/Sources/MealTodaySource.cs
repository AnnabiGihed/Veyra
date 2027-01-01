namespace Veyra.Application.Features.Today.Sources;

using Pivot.Framework.Application.Abstractions.Messaging;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Meals.GetPlan;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Fills the meals of the date.
/// </summary>
/// <param name="sender">Reads the week in force.</param>
public sealed class MealTodaySource(ISender sender) : ITodaySource
{
	#region Constants
	/// <summary>
	/// The days of a week.
	/// </summary>
	private const int DaysPerWeek = 7;
	#endregion

	#region ITodaySource Implementation
	/// <inheritdoc />
	public VeyraFeature Feature => VeyraFeature.Meals;

	/// <inheritdoc />
	public async Task<Result<TodayView>> AddAsync(TodayView view, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(view);
		var monday = view.Date.AddDays(-(((int)view.Date.DayOfWeek + DaysPerWeek - 1) % DaysPerWeek));
		var week = await sender.Send(new GetMealPlanQuery(monday), cancellationToken).ConfigureAwait(false);
		return TodaySections.From(
			week,
			plan =>
			{
				var meals = plan.Slots.Where(slot => slot.Date == view.Date).ToList();
				return view with { Meals = new TodayMeals(meals, meals.Count == 0 ? TodaySections.NothingPlanned : null) };
			},
			reason => view with { Meals = new TodayMeals([], reason) });
	}
	#endregion
}
