namespace Veyra.Application.Features.Notifications.Sources;

using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.Application.Features.Meals.GetPlan;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Meals;
using Veyra.Domain.Features.Notifications;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Proposes a reminder for every planned meal at a fixed local time per kind of meal.
/// </summary>
/// <param name="sender">Reads the week in force with the recipe names.</param>
public sealed class MealReminderSource(ISender sender) : IReminderSource
{
	#region Constants
	/// <summary>
	/// The days of a week.
	/// </summary>
	private const int DaysPerWeek = 7;
	#endregion

	#region IReminderSource Implementation
	/// <inheritdoc />
	public VeyraFeature? Feature => VeyraFeature.Meals;

	/// <inheritdoc />
	public async Task<IReadOnlyList<ReminderCandidate>> ReadAsync(ReminderWindow window, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(window);
		List<ReminderCandidate> candidates = [];
		var monday = window.First.AddDays(-(((int)window.First.DayOfWeek + DaysPerWeek - 1) % DaysPerWeek));
		for (; monday <= window.Last; monday = monday.AddDays(DaysPerWeek))
		{
			var week = await sender.Send(new GetMealPlanQuery(monday), cancellationToken).ConfigureAwait(false);

			// A week without a plan, or one that cannot be composed, has nothing to remind of.
			if (week.IsSuccess)
			{
				// A meal that is skipped or eaten elsewhere keeps its place in the budget of the day, so nothing else returns.
				candidates.AddRange(week.Value.Slots.Select(slot => new ReminderCandidate(
					ReminderCategory.Meal,
					window.At(slot.Date, TimeOf(slot.Kind)),
					slot.StableId,
					0,
					$"Meal.{slot.Kind}",
					slot.RecipeName,
					slot.State != SlotState.Planned)));
			}
		}

		return candidates;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Gives the usual time of a kind of meal.
	/// </summary>
	/// <param name="kind">The kind.</param>
	/// <returns>The local time.</returns>
	private static TimeOnly TimeOf(MealKind kind) => kind switch
	{
		MealKind.Breakfast => new TimeOnly(8, 0),
		MealKind.Lunch => new TimeOnly(12, 30),
		MealKind.Snack => new TimeOnly(15, 30),
		_ => new TimeOnly(18, 30),
	};
	#endregion
}
