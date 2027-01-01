namespace Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Compares the planned and the logged sleep of one week.
/// </summary>
/// <param name="Monday">The first day of the week.</param>
/// <param name="NightsLogged">The number of wake dates with a log.</param>
/// <param name="AverageActualMinutes">The average logged sleep, or <see langword="null"/> without logs.</param>
/// <param name="AveragePlannedMinutes">The average planned sleep, or <see langword="null"/> without a plan.</param>
public sealed record SleepWeekSummary(DateOnly Monday, int NightsLogged, int? AverageActualMinutes, int? AveragePlannedMinutes)
{
	#region Factory Methods
	/// <summary>
	/// Summarizes a week. On a date with several logs the manual one counts, otherwise the longest.
	/// </summary>
	/// <param name="monday">The first day of the week.</param>
	/// <param name="logs">The logs, possibly of more days than the week.</param>
	/// <param name="planned">The planned nights, one per date.</param>
	/// <returns>The summary of the seven days from <paramref name="monday"/>.</returns>
	public static SleepWeekSummary From(DateOnly monday, IEnumerable<SleepLog> logs, IEnumerable<PlannedNight> planned)
	{
		var end = monday.AddDays(SleepSettings.DaysPerWeek);
		var actual = logs.Where(log => log.Date >= monday && log.Date < end)
			.GroupBy(log => log.Date)
			.Select(night => night.OrderBy(log => log.Source).ThenByDescending(log => log.DurationMinutes).First().DurationMinutes)
			.ToList();
		var reserved = planned.Where(night => night.Date >= monday && night.Date < end).Select(night => night.SleepMinutes).ToList();
		return new SleepWeekSummary(monday, actual.Count, Average(actual), Average(reserved));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Averages durations.
	/// </summary>
	/// <param name="minutes">The durations.</param>
	/// <returns>The rounded average, or <see langword="null"/> without durations.</returns>
	private static int? Average(List<int> minutes) => minutes.Count == 0 ? null : (int)Math.Round(minutes.Average());
	#endregion
}
