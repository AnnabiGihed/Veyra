namespace Veyra.Domain.Tests.Features.Scheduling;

using Veyra.Domain.Features.Routines;
using Veyra.Domain.Features.Scheduling;
using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the calculation of a day.
/// </summary>
public sealed class DayPlannerTests
{
	#region Work Day Tests
	/// <summary>
	/// Verifies the backward calculation on site with a flexible task moved to the evening before.
	/// </summary>
	[Fact]
	public void Plan_OnSiteDay_CountsBackFromWork()
	{
		var shower = PlanningExamples.Task("Shower", 15, RoutinePlacement.Morning);
		var breakfast = PlanningExamples.Task("Breakfast", 20, RoutinePlacement.Morning, false, 1);
		var bag = PlanningExamples.Task("Bag", 10, RoutinePlacement.Either, false, 2);
		var date = PlanningExamples.Monday;

		var plan = PlanningExamples.Plan(date, tasks: [shower, breakfast, bag]);

		Assert.Equal(new TimeOnly(7, 15), plan.WakeLocal);
		Assert.Equal(PlanningExamples.Utc(date, 7, 10), plan.LeaveAtUtc);
		Assert.Equal(PlanningExamples.Utc(date.AddDays(-1), 22, 0), plan.LightsOutAtUtc);
		Assert.Equal(PlanningExamples.Utc(date.AddDays(-1), 21, 30), plan.WindDownAtUtc);
		Assert.Equal(10, plan.MorningSlackMinutes);
		var evening = Assert.Single(plan.Tasks, task => task.Placement == DayPart.Evening);
		Assert.Equal(PlanningExamples.Utc(date.AddDays(-1), 21, 20), evening.StartAtUtc);
		Assert.Empty(plan.Conflicts);
	}

	/// <summary>
	/// Verifies that the wake time is rounded down to five minutes.
	/// </summary>
	[Fact]
	public void Plan_UnevenDurations_RoundsWakeDown()
	{
		var plan = PlanningExamples.Plan(PlanningExamples.Monday, PlanningExamples.Settings() with { CommuteMinutes = 32 });

		Assert.Equal(new TimeOnly(7, 45), plan.WakeLocal);
	}

	/// <summary>
	/// Verifies that remote work needs no commute.
	/// </summary>
	[Fact]
	public void Plan_RemoteOverride_HasNoDeparture()
	{
		var plan = PlanningExamples.Plan(PlanningExamples.Monday, change: new DayChange(DayOverrideKind.RemoteWork, null, 0));

		Assert.Equal(new TimeOnly(8, 40), plan.WakeLocal);
		Assert.Null(plan.LeaveAtUtc);
		Assert.Equal(0, plan.CommuteMinutes);
	}

	/// <summary>
	/// Verifies that a disruption moves the departure.
	/// </summary>
	[Fact]
	public void Plan_Disruption_LeavesEarlier()
	{
		var plan = PlanningExamples.Plan(PlanningExamples.Monday, change: new DayChange(DayOverrideKind.Disruption, null, 20));

		Assert.Equal(PlanningExamples.Utc(PlanningExamples.Monday, 6, 50), plan.LeaveAtUtc);
		Assert.Contains(PlanReason.Disruption, plan.Reasons);
	}

	/// <summary>
	/// Verifies that a dependency keeps a flexible task in the morning after the task it needs.
	/// </summary>
	[Fact]
	public void Plan_FlexibleTaskAfterMorningTask_StaysInMorningInOrder()
	{
		var shower = PlanningExamples.Task("Shower", 15, RoutinePlacement.Morning, position: 5);
		var dress = PlanningExamples.Task("Dress", 10, RoutinePlacement.Either, position: 0, dependsOn: shower);

		var plan = PlanningExamples.Plan(PlanningExamples.Monday, tasks: [dress, shower]);

		Assert.Equal("Shower,Dress", string.Join(',', plan.Tasks.Select(task => task.Name)));
		Assert.All(plan.Tasks, task => Assert.Equal(DayPart.Morning, task.Placement));
	}
	#endregion

	#region Free Day Tests
	/// <summary>
	/// Verifies that a free day without a free-day wake time has no alarm.
	/// </summary>
	[Fact]
	public void Plan_FreeDayWithoutWake_HasNoAlarm()
	{
		var plan = PlanningExamples.Plan(PlanningExamples.Monday.AddDays(5), PlanningExamples.Settings() with { FreeDayWake = null });

		Assert.Null(plan.WakeAtUtc);
		Assert.Contains(PlanReason.NoAlarm, plan.Reasons);
	}

	/// <summary>
	/// Verifies that illness frees the day and leaves optional tasks out.
	/// </summary>
	[Fact]
	public void Plan_Sick_DropsOptionalTasks()
	{
		var required = PlanningExamples.Task("Medicine", 5, RoutinePlacement.Morning);
		var optional = PlanningExamples.Task("Stretch", 15, RoutinePlacement.Morning, false);

		var plan = PlanningExamples.Plan(PlanningExamples.Monday, change: new DayChange(DayOverrideKind.Sick, null, 0), tasks: [required, optional]);

		Assert.Equal("Medicine", Assert.Single(plan.Tasks).Name);
		Assert.Equal(new TimeOnly(8, 0), plan.WakeLocal);
	}

	/// <summary>
	/// Verifies that a legal holiday is free unless the person works on it.
	/// </summary>
	[Fact]
	public void Plan_Holiday_IsFreeUnlessWorked()
	{
		var holiday = new DateOnly(2027, 5, 6);

		var free = PlanningExamples.Plan(holiday);
		var worked = PlanningExamples.Plan(holiday, change: new DayChange(DayOverrideKind.WorkOnHoliday, null, 0));

		Assert.Contains(PlanReason.Holiday, free.Reasons);
		Assert.Null(free.LeaveAtUtc);
		Assert.NotNull(worked.LeaveAtUtc);
	}
	#endregion

	#region Conflict Tests
	/// <summary>
	/// Verifies that an early wake is reported with ways out and sleep stays complete.
	/// </summary>
	[Fact]
	public void Plan_WakeBeforeEarliest_ReportsConflictWithoutShorteningSleep()
	{
		var stretch = PlanningExamples.Task("Stretch", 30, RoutinePlacement.Morning, false);
		var settings = PlanningExamples.Settings() with { EarliestWake = new TimeOnly(7, 30) };

		var plan = PlanningExamples.Plan(PlanningExamples.Monday, settings, tasks: [stretch]);

		Assert.Equal([PlanConflict.EarliestWakeExceeded], plan.Conflicts);
		Assert.Contains(plan.Suggestions, suggestion => suggestion is { Kind: PlanSuggestionKind.DropOptionalTasks, Minutes: 30 });
		Assert.Contains(plan.Suggestions, suggestion => suggestion is { Kind: PlanSuggestionKind.KeepAsIs, Minutes: 10 });
		Assert.Equal(495, (plan.WakeAtUtc - plan.LightsOutAtUtc)?.TotalMinutes);
	}

	/// <summary>
	/// Verifies the latest bedtime, both at the limit and past it.
	/// </summary>
	/// <param name="hour">The latest bedtime hour.</param>
	/// <param name="minute">The latest bedtime minute.</param>
	/// <param name="isExceeded">Whether a conflict is expected.</param>
	[Theory]
	[InlineData(23, 35, false)]
	[InlineData(23, 30, true)]
	public void Plan_LatestBedtime_IsComparedWithLightsOut(int hour, int minute, bool isExceeded)
	{
		var settings = PlanningExamples.Settings() with { LatestBedtime = new TimeOnly(hour, minute) };

		var plan = PlanningExamples.Plan(PlanningExamples.Monday, settings);

		Assert.Equal(isExceeded, plan.Conflicts.Contains(PlanConflict.LatestBedtimeExceeded));
	}

	/// <summary>
	/// Verifies that an evening routine that would start before the person is home is reported.
	/// </summary>
	[Fact]
	public void Plan_LongEveningAfterLateWork_ReportsOverlap()
	{
		var chores = PlanningExamples.Task("Chores", 240, RoutinePlacement.Evening);
		var days = PlanningExamples.Settings().Days
			.Select(day => day.Location == WorkLocation.None ? day : day with { End = new TimeOnly(19, 0) })
			.ToList();

		var plan = PlanningExamples.Plan(PlanningExamples.Monday.AddDays(1), PlanningExamples.Settings() with { Days = days }, tasks: [chores]);

		Assert.Contains(PlanConflict.EveningOverlap, plan.Conflicts);
	}
	#endregion

	#region Clock Change Tests
	/// <summary>
	/// Verifies that a skipped wake time moves to the end of the gap and sleep keeps its length.
	/// </summary>
	[Fact]
	public void Plan_WakeInSpringGap_RingsAfterGapWithFullSleep()
	{
		var settings = PlanningExamples.Settings() with { FreeDayWake = new TimeOnly(2, 30) };

		var plan = PlanningExamples.Plan(new DateOnly(2027, 3, 28), settings);

		Assert.Equal(ClockChange.Skipped, plan.ClockChange);
		Assert.Equal(new TimeOnly(3, 0), plan.WakeLocal);
		Assert.Equal(495, (plan.WakeAtUtc - plan.LightsOutAtUtc)?.TotalMinutes);
	}

	/// <summary>
	/// Verifies that a morning which contains the skipped hour keeps its full length.
	/// </summary>
	[Fact]
	public void Plan_MorningAcrossSpringGap_KeepsWholeMorning()
	{
		var sunday = new DateOnly(2027, 3, 28);
		var settings = PlanningExamples.Settings() with
		{
			Days = [.. Enum.GetValues<DayOfWeek>().Select(day => new WorkHours(day, WorkLocation.Remote, new TimeOnly(4, 0), new TimeOnly(12, 0)))],
		};

		var plan = PlanningExamples.Plan(sunday, settings, tasks: [PlanningExamples.Task("Exercise", 90, RoutinePlacement.Morning)]);

		Assert.Equal(new TimeOnly(1, 10), plan.WakeLocal);
		Assert.Equal(PlanningExamples.Utc(sunday, 0, 10), plan.WakeAtUtc);
		Assert.Equal(PlanningExamples.Utc(sunday, 2, 0), plan.WorkStartAtUtc);
	}
	#endregion

	#region Review Tests
	/// <summary>
	/// Verifies that late work conflicts with an early start also when there is no evening task, and that sleep is kept.
	/// </summary>
	[Fact]
	public void Plan_LateWorkThenEarlyStartWithoutTasks_ReportsOverlap()
	{
		var settings = PlanningExamples.Settings() with
		{
			Days = [.. Enum.GetValues<DayOfWeek>().Select(day => new WorkHours(day, WorkLocation.OnSite, new TimeOnly(15, 0), new TimeOnly(23, 0)))],
		};

		var plan = PlanningExamples.Plan(PlanningExamples.Monday.AddDays(1), settings, new DayChange(DayOverrideKind.EarlyStart, new TimeOnly(6, 0), 0));

		Assert.Contains(PlanConflict.EveningOverlap, plan.Conflicts);
		Assert.Equal(480, plan.SleepMinutes);
	}

	/// <summary>
	/// Verifies that a free day without an alarm says that required tasks are not planned, and that this is hidden without routines.
	/// </summary>
	[Fact]
	public void Plan_FreeDayWithoutAlarm_SaysRequiredTasksAreNotPlanned()
	{
		var settings = PlanningExamples.Settings() with { FreeDayWake = null };
		var pills = PlanningExamples.Task("Pills", 5, RoutinePlacement.Morning);

		var plan = PlanningExamples.Plan(PlanningExamples.Monday.AddDays(5), settings, tasks: [pills]);

		Assert.Contains(PlanReason.RequiredTasksNotPlanned, plan.Reasons);
		Assert.DoesNotContain(PlanReason.RequiredTasksNotPlanned, plan.WithoutRoutines().Reasons);
		Assert.DoesNotContain(PlanReason.RequiredTasksNotPlanned, PlanningExamples.Plan(PlanningExamples.Monday.AddDays(5), settings).Reasons);
	}

	/// <summary>
	/// Verifies that sleep keeps its length in the night the clock goes back.
	/// </summary>
	[Fact]
	public void Plan_AutumnChange_KeepsSleepLength()
	{
		var plan = PlanningExamples.Plan(new DateOnly(2027, 10, 31));

		Assert.Equal(480, plan.SleepMinutes);
		Assert.Equal(495, (plan.WakeAtUtc - plan.LightsOutAtUtc)?.TotalMinutes);
		Assert.Equal(new TimeOnly(8, 0), plan.WakeLocal);
	}
	#endregion
}
