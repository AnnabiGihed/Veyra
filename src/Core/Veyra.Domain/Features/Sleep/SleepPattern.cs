namespace Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Summarizes how long a person sleeps before work days and before free days. The averages follow the Munich
///               Chronotype Questionnaire, see docs/reference/planning-policies.md.
/// </summary>
/// <param name="WorkNightMinutes">The average sleep before a work day, or <see langword="null"/> when no day is worked.</param>
/// <param name="FreeNightMinutes">The average sleep before a free day, or <see langword="null"/> when every day is worked.</param>
/// <param name="WeekAverageMinutes">The average of a week, with each kind of night counted as often as it occurs.</param>
/// <param name="WeeklyLossMinutes">The sleep that the nights before work days lack in a week against that average; zero when they lack none.</param>
public sealed record SleepPattern(
	int? WorkNightMinutes,
	int? FreeNightMinutes,
	int WeekAverageMinutes,
	int WeeklyLossMinutes)
{
	#region Constants
	/// <summary>
	/// The fewest nights that say something about a person; a week has every weekday once.
	/// </summary>
	public const int MinimumNights = 7;

	/// <summary>
	/// The fewest nights of each kind that occurs, so that one odd night does not stand for all.
	/// </summary>
	public const int MinimumNightsOfKind = 2;
	#endregion

	#region Factory Methods
	/// <summary>
	/// Works out the pattern of logged nights.
	/// </summary>
	/// <param name="settings">The work week and the time to fall asleep.</param>
	/// <param name="nights">One log for each wake date.</param>
	/// <returns>The pattern, or <see langword="null"/> when the nights are too few.</returns>
	public static SleepPattern? Find(SleepSettings settings, IReadOnlyCollection<SleepLog> nights)
	{
		ArgumentNullException.ThrowIfNull(settings);
		ArgumentNullException.ThrowIfNull(nights);
		var byWork = nights.ToLookup(night => IsWorked(settings, night.Date.DayOfWeek), night => SleptMinutes(settings, night));
		var work = byWork[true].ToList();
		var free = byWork[false].ToList();
		var workDays = settings.Days.Count(day => IsWorked(settings, day.Day));
		var freeDays = SleepSettings.DaysPerWeek - workDays;
		if (nights.Count < MinimumNights || IsTooFew(work, workDays) || IsTooFew(free, freeDays))
		{
			return null;
		}

		double? workAverage = workDays == 0 ? null : work.Average();
		double? freeAverage = freeDays == 0 ? null : free.Average();
		var week = (((workAverage ?? 0) * workDays) + ((freeAverage ?? 0) * freeDays)) / SleepSettings.DaysPerWeek;
		var loss = workAverage is { } average ? Math.Max(0, week - average) * workDays : 0;
		return new SleepPattern(Round(workAverage), Round(freeAverage), (int)Math.Round(week), (int)Math.Round(loss));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Tells whether a weekday is worked.
	/// </summary>
	/// <param name="settings">The work week.</param>
	/// <param name="day">The weekday.</param>
	/// <returns><see langword="true"/> when the person works on it, at any place.</returns>
	private static bool IsWorked(SleepSettings settings, DayOfWeek day) => settings.HoursOf(day).Location != WorkLocation.None;

	/// <summary>
	/// Tells whether a kind of night that occurs every week was logged too seldom.
	/// </summary>
	/// <param name="minutes">The logged nights of that kind.</param>
	/// <param name="daysPerWeek">How often the kind occurs in a week.</param>
	/// <returns><see langword="true"/> when the average would mean little.</returns>
	private static bool IsTooFew(List<int> minutes, int daysPerWeek) => daysPerWeek > 0 && minutes.Count < MinimumNightsOfKind;

	/// <summary>
	/// Estimates the sleep of a night. A night entered by hand runs from going to bed, so the time to fall asleep goes off;
	/// an import already starts at falling asleep.
	/// </summary>
	/// <param name="settings">The time to fall asleep.</param>
	/// <param name="night">The night.</param>
	/// <returns>The minutes, zero or more.</returns>
	private static int SleptMinutes(SleepSettings settings, SleepLog night) =>
		Math.Max(0, night.DurationMinutes - (night.Source == SleepSource.Manual ? settings.SleepOnsetMinutes : 0));

	/// <summary>
	/// Rounds an average that may be missing.
	/// </summary>
	/// <param name="minutes">The average.</param>
	/// <returns>Whole minutes, or <see langword="null"/>.</returns>
	private static int? Round(double? minutes) => minutes is { } value ? (int)Math.Round(value) : null;
	#endregion
}
