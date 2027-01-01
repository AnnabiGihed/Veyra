namespace Veyra.Domain.Features.Hydration;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Spreads the reminders of a day evenly over the waking hours, outside quiet hours, and says which of them a drink settled.
/// </summary>
public static class WaterPacing
{
	#region Constants
	/// <summary>
	/// The minutes after a drink in which a reminder is settled.
	/// </summary>
	public const int RestMinutes = 45;
	#endregion

	#region Public Methods
	/// <summary>
	/// Calculates the reminder times of a day. At most as many as drinks of the first quick amount make up the target. Neither
	/// the time of day nor the drinks play a part, so a time never moves during the day.
	/// </summary>
	/// <param name="choices">The choices of the person, with the waking hours of the day.</param>
	/// <param name="targetMl">The target of the day.</param>
	/// <returns>The times from the start of the waking hours on; empty when reminders are off or there is no target.</returns>
	public static IReadOnlyList<TimeOnly> Slots(HydrationDetails choices, int targetMl)
	{
		ArgumentNullException.ThrowIfNull(choices);
		if (!choices.RemindersEnabled || targetMl <= 0)
		{
			return [];
		}

		var eligible = Enumerable.Range(0, Offset(choices.WakingFrom, choices.WakingTo))
			.Where(offset => !IsQuiet(choices, choices.WakingFrom.AddMinutes(offset)))
			.ToList();
		var drinks = (int)Math.Ceiling((decimal)targetMl / choices.QuickAmountsMl[0]);
		var count = Math.Min(Math.Min(drinks, choices.MaxRemindersPerDay), eligible.Count);
		return Enumerable.Range(1, count)
			.Select(index => choices.WakingFrom.AddMinutes(eligible[index * eligible.Count / (count + 1)]))
			.ToList();
	}

	/// <summary>
	/// Checks whether a reminder is needed no more: the target is reached, or something was drunk shortly before it.
	/// </summary>
	/// <param name="at">The instant of the reminder.</param>
	/// <param name="targetMl">The target of the day.</param>
	/// <param name="entries">The drinks of the day; their sum is compared with the target.</param>
	/// <param name="following">The drinks of the next date, which can only rest a reminder that falls after midnight.</param>
	/// <returns>True when the reminder is settled.</returns>
	public static bool IsSettled(DateTimeOffset at, int targetMl, IReadOnlyCollection<WaterEntry> entries, IReadOnlyCollection<WaterEntry> following)
	{
		ArgumentNullException.ThrowIfNull(entries);
		ArgumentNullException.ThrowIfNull(following);
		return entries.Sum(entry => entry.AmountMl) >= targetMl
			|| entries.Concat(following).Any(entry => entry.ConsumedAtUtc <= at && at - entry.ConsumedAtUtc < TimeSpan.FromMinutes(RestMinutes));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Counts the minutes from one time of day to another, across midnight if needed.
	/// </summary>
	/// <param name="from">The start.</param>
	/// <param name="to">The end.</param>
	/// <returns>The minutes.</returns>
	private static int Offset(TimeOnly from, TimeOnly to) => (int)(to - from).TotalMinutes;

	/// <summary>
	/// Checks whether a time falls in the quiet hours.
	/// </summary>
	/// <param name="choices">The choices.</param>
	/// <param name="time">The time.</param>
	/// <returns>True when quiet.</returns>
	private static bool IsQuiet(HydrationDetails choices, TimeOnly time) =>
		choices is { QuietFrom: { } from, QuietTo: { } to } && time.IsBetween(from, to);
	#endregion
}
