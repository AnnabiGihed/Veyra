namespace Veyra.Domain.Features.Routines;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Translates between weekday sets and single days.
/// </summary>
public static class WeekdaysExtensions
{
	#region Public Methods
	/// <summary>
	/// Gives the set that holds one day.
	/// </summary>
	/// <param name="day">The day.</param>
	/// <returns>The set.</returns>
	public static Weekdays ToWeekdays(this DayOfWeek day) => day switch
	{
		DayOfWeek.Monday => Weekdays.Monday,
		DayOfWeek.Tuesday => Weekdays.Tuesday,
		DayOfWeek.Wednesday => Weekdays.Wednesday,
		DayOfWeek.Thursday => Weekdays.Thursday,
		DayOfWeek.Friday => Weekdays.Friday,
		DayOfWeek.Saturday => Weekdays.Saturday,
		DayOfWeek.Sunday => Weekdays.Sunday,
		_ => Weekdays.None,
	};

	/// <summary>
	/// Combines days into a set.
	/// </summary>
	/// <param name="days">The days.</param>
	/// <returns>The set; <see cref="Weekdays.None"/> without days.</returns>
	public static Weekdays ToWeekdays(this IEnumerable<DayOfWeek> days) =>
		days.Aggregate(Weekdays.None, (set, day) => set | day.ToWeekdays());

	/// <summary>
	/// Lists the days of a set from Monday to Sunday.
	/// </summary>
	/// <param name="set">The set.</param>
	/// <returns>The days.</returns>
	public static IReadOnlyList<DayOfWeek> ToDays(this Weekdays set) =>
		[.. Enum.GetValues<DayOfWeek>().Where(day => set.HasFlag(day.ToWeekdays())).OrderBy(day => day.ToWeekdays())];
	#endregion
}
