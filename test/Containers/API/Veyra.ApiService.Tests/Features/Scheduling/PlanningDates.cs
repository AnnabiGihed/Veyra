namespace Veyra.ApiService.Tests.Features.Scheduling;

using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives the dates and instants of the tests that pin the clock, in the default zone of an account.
/// </summary>
internal static class PlanningDates
{
	#region Static Instances
	/// <summary>
	/// The default zone of an account.
	/// </summary>
	private static readonly TimeZoneInfo Zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Brussels");
	#endregion

	#region Public Methods
	/// <summary>
	/// Gives a coming day that is not a holiday, so that the usual working week applies to it.
	/// </summary>
	/// <returns>The first such date at least two days ahead.</returns>
	public static DateOnly WorkingDay()
	{
		var date = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(2);
		while (BelgianHolidays.IsHoliday(date))
		{
			date = date.AddDays(1);
		}

		return date;
	}

	/// <summary>
	/// Gives the instant of a wall-clock time.
	/// </summary>
	/// <param name="date">The local date.</param>
	/// <param name="hour">The local hour.</param>
	/// <returns>The instant in UTC.</returns>
	public static DateTimeOffset At(DateOnly date, int hour) => LocalTimeResolver.Resolve(date.ToDateTime(new TimeOnly(hour, 0)), Zone).AtUtc;

	/// <summary>
	/// Gives the local wall-clock time of an instant.
	/// </summary>
	/// <param name="instant">The instant.</param>
	/// <returns>The local time.</returns>
	public static TimeOnly LocalTime(DateTimeOffset instant) => TimeOnly.FromDateTime(LocalTimeResolver.ToLocal(instant, Zone));
	#endregion
}
