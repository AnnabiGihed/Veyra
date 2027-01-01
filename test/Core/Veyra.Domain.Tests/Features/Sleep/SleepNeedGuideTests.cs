namespace Veyra.Domain.Tests.Features.Sleep;

using Veyra.Domain.Features.Sleep;
using Veyra.Domain.Tests.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Checks the recommended sleep need against worked examples.
/// </summary>
public sealed class SleepNeedGuideTests
{
	#region Age Tests
	/// <summary>
	/// Verifies the limits of the age groups.
	/// </summary>
	/// <param name="age">The age in years.</param>
	/// <param name="expected">The group, or null when there is none.</param>
	[Theory]
	[InlineData(12, null)]
	[InlineData(13, SleepAgeGroup.Teenager)]
	[InlineData(17, SleepAgeGroup.Teenager)]
	[InlineData(18, SleepAgeGroup.Adult)]
	[InlineData(64, SleepAgeGroup.Adult)]
	[InlineData(65, SleepAgeGroup.Senior)]
	public void FindAgeGroup_AtTheLimits_ReturnsTheGroup(int age, SleepAgeGroup? expected) => Assert.Equal(expected, SleepNeedGuide.FindAgeGroup(age));

	/// <summary>
	/// Verifies that the age alone gives the middle of the published range.
	/// </summary>
	/// <param name="ageGroup">The age group.</param>
	/// <param name="minimum">The start of the range.</param>
	/// <param name="maximum">The end of the range.</param>
	/// <param name="expected">The recommendation.</param>
	[Theory]
	[InlineData(SleepAgeGroup.Teenager, 480, 600, 540)]
	[InlineData(SleepAgeGroup.Adult, 420, 540, 480)]
	[InlineData(SleepAgeGroup.Senior, 420, 480, 450)]
	public void Recommend_WithoutNights_ReturnsTheMiddle(SleepAgeGroup ageGroup, int minimum, int maximum, int expected)
	{
		var need = SleepNeedGuide.Recommend(ageGroup, PlanningExamples.Settings(), []);

		Assert.Equal(new SleepRecommendation(ageGroup, minimum, maximum, expected, 0, null), need);
	}
	#endregion

	#region Pattern Tests
	/// <summary>
	/// Verifies the weekly average and the weekly loss: five nights of 7 hours and two of 9 hours are 53 hours a week.
	/// </summary>
	[Fact]
	public void Recommend_ShortWorkNights_AveragesTheWeek()
	{
		var need = SleepNeedGuide.Recommend(SleepAgeGroup.Adult, WorkWeek(5), Nights(7, date => IsWeekend(date) ? 540 : 420));

		Assert.Equal(new SleepPattern(420, 540, 454, 171), need.Pattern);
		Assert.Equal(450, need.RecommendedMinutes);
		Assert.Equal(7, need.NightsLogged);
	}

	/// <summary>
	/// Verifies that a pattern outside the range is brought to its edge.
	/// </summary>
	/// <param name="minutes">The sleep of every night.</param>
	/// <param name="expected">The recommendation.</param>
	[Theory]
	[InlineData(330, 420)]
	[InlineData(620, 540)]
	public void Recommend_PatternOutsideTheRange_ReturnsTheEdge(int minutes, int expected)
	{
		var need = SleepNeedGuide.Recommend(SleepAgeGroup.Adult, WorkWeek(5), Nights(14, _ => minutes));

		Assert.Equal(expected, need.RecommendedMinutes);
		Assert.Equal(minutes, need.Pattern?.WeekAverageMinutes);
		Assert.Equal(0, need.Pattern?.WeeklyLossMinutes);
	}

	/// <summary>
	/// Verifies that too few nights, or too few of one kind, count only as a number.
	/// </summary>
	/// <param name="nights">The logged nights from a Monday on.</param>
	[Theory]
	[InlineData(6)]
	[InlineData(5)]
	public void Recommend_TooFewNights_UsesOnlyTheAge(int nights)
	{
		var need = SleepNeedGuide.Recommend(SleepAgeGroup.Adult, WorkWeek(5), Nights(nights, _ => 500));

		Assert.Null(need.Pattern);
		Assert.Equal((480, nights), (need.RecommendedMinutes, need.NightsLogged));
	}

	/// <summary>
	/// Verifies that one free night out of eight does not stand for all free nights.
	/// </summary>
	[Fact]
	public void Recommend_OneFreeNight_UsesOnlyTheAge()
	{
		var nights = Nights(14, _ => 500).Where(log => log.Date.DayOfWeek != DayOfWeek.Sunday && log.Date != PlanningExamples.Monday.AddDays(5));

		Assert.Null(SleepNeedGuide.Recommend(SleepAgeGroup.Adult, WorkWeek(5), nights).Pattern);
	}

	/// <summary>
	/// Verifies that a week with only one kind of night needs no other.
	/// </summary>
	/// <param name="workDays">The worked days of a week.</param>
	[Theory]
	[InlineData(0)]
	[InlineData(7)]
	public void Recommend_OneKindOfNight_AveragesIt(int workDays)
	{
		var pattern = SleepNeedGuide.Recommend(SleepAgeGroup.Adult, WorkWeek(workDays), Nights(7, _ => 480)).Pattern;

		Assert.Equal(new SleepPattern(workDays == 0 ? null : 480, workDays == 0 ? 480 : null, 480, 0), pattern);
	}

	/// <summary>
	/// Verifies that the time to fall asleep goes off a night entered by hand, which also counts before an import.
	/// </summary>
	[Fact]
	public void Recommend_ManualNight_LeavesOutFallingAsleep()
	{
		var imported = Nights(7, _ => 600);
		var manual = Nights(7, _ => 495, SleepSource.Manual);

		var need = SleepNeedGuide.Recommend(SleepAgeGroup.Adult, WorkWeek(5), imported.Concat(manual));

		Assert.Equal(480, need.Pattern?.WeekAverageMinutes);
		Assert.Equal(7, need.NightsLogged);
	}

	/// <summary>
	/// Verifies that nights cannot be told apart without a saved work week.
	/// </summary>
	[Fact]
	public void Recommend_NoWorkWeek_UsesOnlyTheAge() =>
		Assert.Null(SleepNeedGuide.Recommend(SleepAgeGroup.Adult, null, Nights(14, _ => 500)).Pattern);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Tells whether a date is a Saturday or a Sunday.
	/// </summary>
	/// <param name="date">The date.</param>
	/// <returns>Whether it is in the weekend.</returns>
	private static bool IsWeekend(DateOnly date) => date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;

	/// <summary>
	/// Gives settings with the first days of the week worked and 15 minutes to fall asleep.
	/// </summary>
	/// <param name="days">How many days are worked, from Monday.</param>
	/// <returns>The settings.</returns>
	private static SleepSettings WorkWeek(int days) => PlanningExamples.Settings() with
	{
		Days = Enumerable.Range(0, 7).Select(offset => (DayOfWeek)((offset + 1) % 7)).Select((day, index) => index < days
			? new WorkHours(day, WorkLocation.Remote, new TimeOnly(9, 0), new TimeOnly(17, 0))
			: new WorkHours(day, WorkLocation.None, null, null)).ToList(),
	};

	/// <summary>
	/// Logs nights from a Monday on.
	/// </summary>
	/// <param name="count">How many.</param>
	/// <param name="minutes">The length of the night that ends on a date.</param>
	/// <param name="source">Where the nights come from.</param>
	/// <returns>The logs, one for each date.</returns>
	private static List<SleepLog> Nights(int count, Func<DateOnly, int> minutes, SleepSource source = SleepSource.HealthConnect) =>
		Enumerable.Range(0, count).Select(offset => PlanningExamples.Monday.AddDays(offset)).Select(date =>
		{
			var woke = PlanningExamples.Utc(date, 7, 0);
			var entry = new SleepEntry(date, woke.AddMinutes(-minutes(date)), woke, source, source == SleepSource.Manual ? null : $"night-{date:O}", null);
			return SleepLog.Create(PlanningExamples.Account, entry).Value;
		}).ToList();
	#endregion
}
