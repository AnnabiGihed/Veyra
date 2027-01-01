namespace Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Calculates the ten legal holidays of Belgium for any year.
/// </summary>
public static class BelgianHolidays
{
	#region Constants
	/// <summary>
	/// The days from Easter Sunday to Ascension.
	/// </summary>
	private const int AscensionOffset = 39;

	/// <summary>
	/// The days from Easter Sunday to Whit Monday.
	/// </summary>
	private const int WhitMondayOffset = 50;
	#endregion

	#region Public Methods
	/// <summary>
	/// Lists the holidays of a year by date.
	/// </summary>
	/// <param name="year">The year in the Gregorian calendar.</param>
	/// <returns>The ten holidays.</returns>
	public static IReadOnlyList<PublicHoliday> Of(int year)
	{
		var easter = Easter(year);
		PublicHoliday[] holidays =
		[
			new(new DateOnly(year, 1, 1), BelgianHoliday.NewYear),
			new(easter.AddDays(1), BelgianHoliday.EasterMonday),
			new(new DateOnly(year, 5, 1), BelgianHoliday.LabourDay),
			new(easter.AddDays(AscensionOffset), BelgianHoliday.Ascension),
			new(easter.AddDays(WhitMondayOffset), BelgianHoliday.WhitMonday),
			new(new DateOnly(year, 7, 21), BelgianHoliday.NationalDay),
			new(new DateOnly(year, 8, 15), BelgianHoliday.Assumption),
			new(new DateOnly(year, 11, 1), BelgianHoliday.AllSaints),
			new(new DateOnly(year, 11, 11), BelgianHoliday.Armistice),
			new(new DateOnly(year, 12, 25), BelgianHoliday.Christmas),
		];
		return [.. holidays.OrderBy(holiday => holiday.Date)];
	}

	/// <summary>
	/// Checks whether a date is a legal holiday.
	/// </summary>
	/// <param name="date">The date.</param>
	/// <returns><see langword="true"/> for a holiday.</returns>
	public static bool IsHoliday(DateOnly date) => Of(date.Year).Any(holiday => holiday.Date == date);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Calculates Easter Sunday with the anonymous Gregorian algorithm, whose constants are part of the algorithm.
	/// </summary>
	/// <param name="year">The year.</param>
	/// <returns>Easter Sunday.</returns>
	private static DateOnly Easter(int year)
	{
		var golden = year % 19;
		var century = year / 100;
		var yearOfCentury = year % 100;
		var epact = ((19 * golden) + century - (century / 4) - ((century - ((century + 8) / 25) + 1) / 3) + 15) % 30;
		var weekday = (32 + (2 * (century % 4)) + (2 * (yearOfCentury / 4)) - epact - (yearOfCentury % 4)) % 7;
		var correction = (golden + (11 * epact) + (22 * weekday)) / 451;
		var marchBased = epact + weekday - (7 * correction) + 114;
		return new DateOnly(year, marchBased / 31, (marchBased % 31) + 1);
	}
	#endregion
}
