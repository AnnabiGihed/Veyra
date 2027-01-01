namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows a week of eating and how it compares with the week before.
/// </summary>
/// <param name="Monday">The first day.</param>
/// <param name="Days">The totals of each day of the week.</param>
/// <param name="AverageKcal">The average of the days with entries.</param>
/// <param name="PreviousAverageKcal">The same of the week before.</param>
/// <param name="ChangeKcal">The difference between the two.</param>
/// <param name="IntakeBudgetExcludesActivity">Always true: burned energy is never added to the budget.</param>
public sealed record FoodWeekView(
	DateOnly Monday,
	IReadOnlyList<FoodDayTotalView> Days,
	decimal? AverageKcal,
	decimal? PreviousAverageKcal,
	decimal? ChangeKcal,
	bool IntakeBudgetExcludesActivity);
