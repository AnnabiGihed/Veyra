namespace Veyra.Domain.Features.Scheduling;

using Veyra.Domain.Features.Routines;
using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Calculates one day from its inputs without clock or storage. Sleep is never shortened; limits that cannot be
///               kept are reported.
/// </summary>
public static class DayPlanner
{
	#region Constants
	/// <summary>
	/// The step to which a calculated wake time is rounded down.
	/// </summary>
	public const int WakeStepMinutes = 5;
	#endregion

	#region Public Methods
	/// <summary>
	/// Plans a day. A work day counts back from the start of work; a free day uses the free-day wake time or has no alarm.
	/// </summary>
	/// <param name="input">The inputs.</param>
	/// <returns>The plan.</returns>
	public static DayPlan Plan(DayPlannerInput input)
	{
		ArgumentNullException.ThrowIfNull(input);
		var sequence = RoutineSequence.Arrange(TasksOf(input));
		var wake = WakeTime(input, sequence);
		return wake is { } local
			? Planned(input, sequence, local)
			: WithoutAlarm(input, sequence);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Describes a day without a wake time, and says so when required tasks cannot be planned on it.
	/// </summary>
	/// <param name="input">The inputs.</param>
	/// <param name="sequence">The tasks of the day.</param>
	/// <returns>The plan without times.</returns>
	private static DayPlan WithoutAlarm(DayPlannerInput input, RoutineSequence sequence)
	{
		var dropsRequired = sequence.Morning.Concat(sequence.Evening).Any(task => task.IsRequired);
		PlanReason[] missing = dropsRequired ? [PlanReason.NoAlarm, PlanReason.RequiredTasksNotPlanned] : [PlanReason.NoAlarm];
		return new DayPlan { Date = input.Date, Reasons = [.. input.Day.Reasons, .. missing] };
	}

	/// <summary>
	/// Selects the tasks of the weekday of the plan date, without optional ones when the day allows none.
	/// </summary>
	/// <param name="input">The inputs.</param>
	/// <returns>The tasks.</returns>
	private static List<RoutineTask> TasksOf(DayPlannerInput input)
	{
		var weekday = input.Date.DayOfWeek.ToWeekdays();
		return [.. input.Tasks.Where(task => !task.IsArchived && task.Days.HasFlag(weekday) && (task.IsRequired || input.Day.AllowsOptionalTasks))];
	}

	/// <summary>
	/// Gives the latest moment at which the morning can end: departure on site, otherwise the start of work.
	/// </summary>
	/// <param name="input">The inputs of a working day.</param>
	/// <returns>The local time.</returns>
	private static DateTime MorningEnd(DayPlannerInput input)
	{
		var start = input.Date.ToDateTime(input.Day.Start!.Value); // Only working days reach this method.
		return input.Day.Location == WorkLocation.OnSite
			? start.AddMinutes(-(CommuteOf(input.Day, input.Settings) + input.Settings.ArrivalBufferMinutes + input.Settings.VariabilityBufferMinutes))
			: start;
	}

	/// <summary>
	/// Gives the one-way commute of a day.
	/// </summary>
	/// <param name="day">The work of the day.</param>
	/// <param name="settings">The settings.</param>
	/// <returns>The minutes; zero unless the person works on site.</returns>
	private static int CommuteOf(EffectiveDay day, SleepSettings settings) =>
		day.Location == WorkLocation.OnSite ? settings.CommuteMinutes + day.ExtraCommuteMinutes : 0;

	/// <summary>
	/// Finds the local wake time.
	/// </summary>
	/// <param name="input">The inputs.</param>
	/// <param name="sequence">The routine of the day.</param>
	/// <returns>The wake time, or <see langword="null"/> for no alarm.</returns>
	private static DateTime? WakeTime(DayPlannerInput input, RoutineSequence sequence)
	{
		if (!input.Day.IsWorking)
		{
			return input.Settings.FreeDayWake is { } free ? input.Date.ToDateTime(free) : null;
		}

		var needed = sequence.Morning.Sum(task => task.DurationMinutes) + input.Settings.GetUpMinutes + input.Settings.MorningBufferMinutes;

		// Counting back between instants keeps the whole morning when the clock changes between waking and leaving (ADR-0018).
		return RoundDown(LocalTimeResolver.ToLocal(Resolve(input, MorningEnd(input)).AddMinutes(-needed), input.Zone));
	}

	/// <summary>
	/// Rounds a time down to the wake step.
	/// </summary>
	/// <param name="time">The time.</param>
	/// <returns>The rounded time.</returns>
	private static DateTime RoundDown(DateTime time) => time.AddTicks(-(time.Ticks % TimeSpan.FromMinutes(WakeStepMinutes).Ticks));

	/// <summary>
	/// Builds the plan of a day with an alarm. Durations are subtracted from instants, so sleep stays right across clock
	/// changes.
	/// </summary>
	/// <param name="input">The inputs.</param>
	/// <param name="sequence">The routine.</param>
	/// <param name="wakeLocal">The local wake time.</param>
	/// <returns>The plan.</returns>
	private static DayPlan Planned(DayPlannerInput input, RoutineSequence sequence, DateTime wakeLocal)
	{
		var settings = input.Settings;
		var wake = LocalTimeResolver.Resolve(wakeLocal, input.Zone);
		var lightsOut = wake.AtUtc.AddMinutes(-(settings.SleepNeedMinutes + settings.SleepOnsetMinutes));
		var windDown = lightsOut.AddMinutes(-settings.WindDownMinutes);

		// Provisional rule: the whole evening routine, hygiene included, ends before the wind-down starts.
		var eveningStart = windDown.AddMinutes(-sequence.Evening.Sum(task => task.DurationMinutes));
		var morningStart = wake.AtUtc.AddMinutes(settings.GetUpMinutes);
		var workStart = input.Day.IsWorking ? Resolve(input, input.Date.ToDateTime(input.Day.Start!.Value)) : (DateTimeOffset?)null; // A working day has a start.
		var morningEnd = input.Day.IsWorking ? Resolve(input, MorningEnd(input)) : (DateTimeOffset?)null;
		var morning = Place(sequence.Morning, morningStart, DayPart.Morning);
		var routineEnd = morningStart.AddMinutes(sequence.Morning.Sum(task => task.DurationMinutes));
		var day = new DayPlan
		{
			Date = input.Date,
			WakeLocal = TimeOnly.FromDateTime(LocalTimeResolver.ToLocal(wake.AtUtc, input.Zone)),
			WakeAtUtc = wake.AtUtc,
			ClockChange = wake.ClockChange,
			LightsOutAtUtc = lightsOut,
			WindDownAtUtc = windDown,
			LeaveAtUtc = input.Day.Location == WorkLocation.OnSite ? morningEnd : null,
			WorkStartAtUtc = workStart,
			CommuteMinutes = CommuteOf(input.Day, settings),
			SleepMinutes = settings.SleepNeedMinutes,
			MorningSlackMinutes = morningEnd is { } end ? Math.Max(0, (int)(end - routineEnd).TotalMinutes) : 0,
			Tasks = [.. Place(sequence.Evening, eveningStart, DayPart.Evening), .. morning],
			Reasons = input.Day.Reasons,
		};
		return PlanConflictDetector.Annotate(day, input, wakeLocal);
	}

	/// <summary>
	/// Resolves a local time in the zone of the inputs.
	/// </summary>
	/// <param name="input">The inputs.</param>
	/// <param name="local">The local time.</param>
	/// <returns>The instant.</returns>
	private static DateTimeOffset Resolve(DayPlannerInput input, DateTime local) => LocalTimeResolver.Resolve(local, input.Zone).AtUtc;

	/// <summary>
	/// Places tasks one after another.
	/// </summary>
	/// <param name="tasks">The ordered tasks.</param>
	/// <param name="start">The start of the first one.</param>
	/// <param name="part">The part of the day.</param>
	/// <returns>The placed tasks.</returns>
	private static List<PlannedTask> Place(IReadOnlyList<RoutineTask> tasks, DateTimeOffset start, DayPart part)
	{
		var placed = new List<PlannedTask>(tasks.Count);
		var next = start;
		foreach (var task in tasks)
		{
			placed.Add(new PlannedTask(task.Id.Value, task.Name, next, task.DurationMinutes, part, task.IsRequired, task.DependsOnId?.Value));
			next = next.AddMinutes(task.DurationMinutes);
		}

		return placed;
	}
	#endregion
}
