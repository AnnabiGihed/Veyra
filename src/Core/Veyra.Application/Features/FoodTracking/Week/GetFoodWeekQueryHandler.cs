namespace Veyra.Application.Features.FoodTracking.Week;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.FoodTracking;
using Veyra.Domain.Features.Meals;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles the week summary.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="entries">The entries.</param>
public sealed class GetFoodWeekQueryHandler(IAccountContext context, IFeatureGate featureGate, IFoodEntryRepository entries)
	: IQueryHandler<GetFoodWeekQuery, FoodWeekView>
{
	#region Constants
	/// <summary>
	/// The days of a week.
	/// </summary>
	private const int DaysPerWeek = 7;
	#endregion

	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<FoodWeekView>> Handle(GetFoodWeekQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.FoodTracking, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<FoodWeekView>();
		}

		if (request.Monday.DayOfWeek != DayOfWeek.Monday)
		{
			return Result.Failure<FoodWeekView>(MealPlanErrors.NotAMonday);
		}

		var found = await entries
			.ListAsync(context.AccountId, request.Monday.AddDays(-DaysPerWeek), request.Monday.AddDays(DaysPerWeek - 1), cancellationToken)
			.ConfigureAwait(false);
		var days = Totals(found, request.Monday);
		var average = Average(days);
		var previous = Average(Totals(found, request.Monday.AddDays(-DaysPerWeek)));
		return new FoodWeekView(request.Monday, days, average, previous, average - previous, true);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Adds up every day of a week.
	/// </summary>
	/// <param name="found">The entries.</param>
	/// <param name="monday">The first day.</param>
	/// <returns>Seven totals.</returns>
	private static List<FoodDayTotalView> Totals(IReadOnlyList<FoodEntry> found, DateOnly monday) =>
	[
		.. Enumerable.Range(0, DaysPerWeek).Select(offset => monday.AddDays(offset)).Select(date =>
		{
			var day = found.Where(entry => entry.Date == date).ToList();
			return new FoodDayTotalView(date, day.Sum(entry => entry.Total.Kcal), day.Sum(entry => entry.Total.Protein), day.Count);
		}),
	];

	/// <summary>
	/// Averages the energy of the days with entries.
	/// </summary>
	/// <param name="days">The days.</param>
	/// <returns>The average, or null without entries.</returns>
	private static decimal? Average(IReadOnlyList<FoodDayTotalView> days)
	{
		var logged = days.Where(day => day.EntryCount > 0).ToList();
		return logged.Count == 0 ? null : Math.Round(logged.Average(day => day.Kcal), 1);
	}
	#endregion
}
