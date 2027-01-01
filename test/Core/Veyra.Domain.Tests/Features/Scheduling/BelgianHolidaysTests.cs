namespace Veyra.Domain.Tests.Features.Scheduling;

using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the legal holidays.
/// </summary>
public sealed class BelgianHolidaysTests
{
	#region Of Tests
	/// <summary>
	/// Verifies the ten dates of a year, including those that depend on Easter.
	/// </summary>
	/// <param name="year">The year.</param>
	/// <param name="expected">The dates as month and day.</param>
	[Theory]
	[InlineData(2026, "01-01,04-06,05-01,05-14,05-25,07-21,08-15,11-01,11-11,12-25")]
	[InlineData(2027, "01-01,03-29,05-01,05-06,05-17,07-21,08-15,11-01,11-11,12-25")]
	public void Of_Year_GivesTheTenHolidays(int year, string expected)
	{
		var dates = BelgianHolidays.Of(year).Select(holiday => holiday.Date.ToString("MM-dd", System.Globalization.CultureInfo.InvariantCulture));

		Assert.Equal(expected, string.Join(',', dates));
	}
	#endregion
}
