namespace Veyra.Domain.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Proposes at most one new day for the latest missed slot.
/// </summary>
public static class Rescheduling
{
	#region Constants
	/// <summary>
	/// The days after the miss within which a new day is proposed.
	/// </summary>
	public const int ReachDays = 3;
	#endregion

	#region Public Methods
	/// <summary>
	/// Finds the suggestion for a day.
	/// </summary>
	/// <param name="week">The plans, sessions and pauses.</param>
	/// <param name="date">The day, normally today.</param>
	/// <returns>The suggestion, or null while paused or while a moved occurrence is still ahead, when nothing was missed or no day is free.</returns>
	public static RescheduleSuggestion? Suggest(ActivityWeek week, DateOnly date)
	{
		ArgumentNullException.ThrowIfNull(week);
		if (IsPaused(week, date) || week.Plans.Any(plan => plan.RescheduledTo >= date))
		{
			return null;
		}

		// A miss on or before a moved one belongs to the absence that was already dealt with.
		var handled = week.Plans.Max(plan => plan.RescheduledFrom);
		for (var back = 1; back <= ReachDays; back++)
		{
			var missedOn = date.AddDays(-back);
			var missed = missedOn <= handled ? null : week.Plans.FirstOrDefault(plan => IsMissed(week, plan, missedOn));
			if (missed is null)
			{
				continue;
			}

			var free = Enumerable.Range(0, ReachDays - back + 1).Select(date.AddDays).Where(day => IsFree(week, day)).ToList();
			return free.Count == 0 ? null : new RescheduleSuggestion(missed.Id.Value, missedOn, free[0]);
		}

		return null;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks whether a day is paused.
	/// </summary>
	/// <param name="week">The data.</param>
	/// <param name="date">The day.</param>
	/// <returns>True when paused.</returns>
	private static bool IsPaused(ActivityWeek week, DateOnly date) => week.Pauses.Any(pause => pause.Covers(date));

	/// <summary>
	/// Checks whether a planned slot was not done on its day, nor made up since.
	/// </summary>
	/// <param name="week">The data.</param>
	/// <param name="plan">The slot.</param>
	/// <param name="date">The day.</param>
	/// <returns>True when missed.</returns>
	private static bool IsMissed(ActivityWeek week, ActivityPlan plan, DateOnly date) =>
		plan.Weekday == date.DayOfWeek
		&& date != plan.RescheduledFrom
		&& plan.CreatedOn <= date
		&& !IsPaused(week, date)
		&& !week.Sessions.Any(session => session.Date >= date && (session.PlanId == plan.Id.Value || (session.Date == date && session.Kind == plan.Kind)));

	/// <summary>
	/// Checks whether a day has nothing planned or done.
	/// </summary>
	/// <param name="week">The data.</param>
	/// <param name="date">The day.</param>
	/// <returns>True when free.</returns>
	private static bool IsFree(ActivityWeek week, DateOnly date) =>
		!IsPaused(week, date)
		&& !week.Plans.Any(plan => plan.OccursOn(date))
		&& !week.Sessions.Any(session => session.Date == date);
	#endregion
}
