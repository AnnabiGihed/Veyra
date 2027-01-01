namespace Veyra.Domain.Tests.Features.Scheduling;

using Veyra.Domain.Features.Routines;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the previews for a late morning and a late night.
/// </summary>
public sealed class LatePreviewTests
{
	#region Late Morning Tests
	/// <summary>
	/// Verifies that spare time absorbs first, then optional tasks, and that the rest makes the person late.
	/// </summary>
	/// <param name="minutesLate">The delay.</param>
	/// <param name="dropped">The number of dropped tasks.</param>
	/// <param name="isOnTime">Whether the person is on time.</param>
	[Theory]
	[InlineData(10, 0, true)]
	[InlineData(30, 1, true)]
	[InlineData(90, 1, false)]
	public void Preview_Delay_DropsOptionalTasksOnly(int minutesLate, int dropped, bool isOnTime)
	{
		var day = Day();

		var preview = LateMorning.Preview(day, new HashSet<Guid>(), minutesLate);

		Assert.Equal(dropped, preview.DroppedTasks.Count);
		Assert.Contains(preview.RemainingTasks, task => string.Equals(task.Name, "Shower", StringComparison.Ordinal));
		Assert.Equal(isOnTime, preview.IsOnTime);
	}

	/// <summary>
	/// Verifies the expected departure and arrival when the delay cannot be absorbed.
	/// </summary>
	[Fact]
	public void Preview_LargeDelay_MovesDepartureAndArrival()
	{
		var preview = LateMorning.Preview(Day(), new HashSet<Guid>(), 60);

		Assert.Equal(PlanningExamples.Utc(PlanningExamples.Monday, 7, 40), preview.ExpectedLeaveAtUtc);
		Assert.Equal(PlanningExamples.Utc(PlanningExamples.Monday, 8, 10), preview.ExpectedArrivalAtUtc);
	}
	#endregion

	#region Late Night Tests
	/// <summary>
	/// Verifies the sleep lost after lights-out and none before it.
	/// </summary>
	/// <param name="minutesAfterLightsOut">The moment relative to lights-out.</param>
	/// <param name="lost">The expected loss.</param>
	[Theory]
	[InlineData(-30, 0)]
	[InlineData(90, 90)]
	public void At_Moment_ReportsLostSleep(int minutesAfterLightsOut, int lost)
	{
		var day = Day();

		var impact = LateNight.At([day], day.LightsOutAtUtc!.Value.AddMinutes(minutesAfterLightsOut)); // A work day has lights-out.

		Assert.Equal(lost, impact?.LostSleepMinutes);
		Assert.Equal(day.WakeAtUtc, impact?.WakeAtUtc);
	}

	/// <summary>
	/// Verifies that there is no preview after the last alarm.
	/// </summary>
	[Fact]
	public void At_AfterLastAlarm_GivesNothing()
	{
		var day = Day();

		Assert.Null(LateNight.At([day], day.WakeAtUtc!.Value)); // A work day has an alarm.
	}
	#endregion

	#region Difference Tests
	/// <summary>
	/// Verifies how proposed days are compared with confirmed ones.
	/// </summary>
	[Fact]
	public void Between_ChangedPlan_ReportsKinds()
	{
		var monday = Day();
		var moved = monday with { WakeAtUtc = monday.WakeAtUtc?.AddMinutes(-20) };
		var tuesday = monday with { Date = monday.Date.AddDays(1) };

		var differences = DayDifference.Between([moved, tuesday], [monday]);

		Assert.Equal(
			[new DayDifference(monday.Date, DayDifferenceKind.WakeMoved, -20), new DayDifference(tuesday.Date, DayDifferenceKind.Added, 0)],
			differences);
		Assert.Equal(DayDifferenceKind.Removed, DayDifference.Between([monday with { WakeAtUtc = null }], [monday])[0].Kind);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Plans a Monday with a required and an optional morning task.
	/// </summary>
	/// <returns>The plan.</returns>
	private static DayPlan Day() => PlanningExamples.Plan(
		PlanningExamples.Monday,
		tasks: [PlanningExamples.Task("Shower", 15, RoutinePlacement.Morning), PlanningExamples.Task("Breakfast", 20, RoutinePlacement.Morning, false, 1)]);
	#endregion
}
