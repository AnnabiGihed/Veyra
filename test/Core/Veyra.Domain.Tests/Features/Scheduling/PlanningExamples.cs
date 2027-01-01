namespace Veyra.Domain.Tests.Features.Scheduling;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Routines;
using Veyra.Domain.Features.Scheduling;
using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Builds the settings, tasks and plans that the planning tests share. The base week is on site from 09:00 on
///               Monday to Friday.
/// </summary>
internal static class PlanningExamples
{
	#region Static Instances
	/// <summary>
	/// The account of the examples.
	/// </summary>
	public static readonly AccountId Account = AccountId.New();

	/// <summary>
	/// The time zone of the sleeper in the examples.
	/// </summary>
	public static readonly TimeZoneInfo Brussels = TimeZoneInfo.FindSystemTimeZoneById("Europe/Brussels");

	/// <summary>
	/// A Monday without holiday or clock change.
	/// </summary>
	public static readonly DateOnly Monday = new(2027, 1, 11);
	#endregion

	#region Public Methods
	/// <summary>
	/// Gives an instant in UTC.
	/// </summary>
	/// <param name="date">The date.</param>
	/// <param name="hour">The hour.</param>
	/// <param name="minute">The minute.</param>
	/// <returns>The instant.</returns>
	public static DateTimeOffset Utc(DateOnly date, int hour, int minute) => new(date.ToDateTime(new TimeOnly(hour, minute)), TimeSpan.Zero);

	/// <summary>
	/// Gives the usual settings.
	/// </summary>
	/// <returns>The settings.</returns>
	public static SleepSettings Settings() => new(
		Enum.GetValues<DayOfWeek>().Select(Usual).ToList(),
		CommuteMode.Bike,
		CommuteMinutes: 30,
		ArrivalBufferMinutes: 10,
		VariabilityBufferMinutes: 10,
		SleepNeedMinutes: 480,
		SleepOnsetMinutes: 15,
		WindDownMinutes: 30,
		GetUpMinutes: 10,
		MorningBufferMinutes: 10,
		FreeDayWake: new TimeOnly(8, 0),
		EarliestWake: null,
		LatestBedtime: null);

	/// <summary>
	/// Creates a routine task on every day.
	/// </summary>
	/// <param name="name">The name.</param>
	/// <param name="minutes">The duration.</param>
	/// <param name="placement">When it may be done.</param>
	/// <param name="isRequired">Whether it may never be dropped.</param>
	/// <param name="position">The place in the order.</param>
	/// <param name="dependsOn">The task done first.</param>
	/// <returns>A routine task, optionally depending on another one.</returns>
	public static RoutineTask Task(
		string name,
		int minutes,
		RoutinePlacement placement,
		bool isRequired = true,
		int position = 0,
		RoutineTask? dependsOn = null) =>
		RoutineTask.Create(
			Account,
			new RoutineTaskDetails(name, RoutineCategory.Other, minutes, isRequired, placement, (Weekdays)127, dependsOn?.Id),
			position).Value;

	/// <summary>
	/// Plans a date with the usual week.
	/// </summary>
	/// <param name="date">The date.</param>
	/// <param name="settings">The settings, or <see langword="null"/> for the usual ones.</param>
	/// <param name="change">The override of the date.</param>
	/// <param name="tasks">The tasks.</param>
	/// <returns>The plan.</returns>
	public static DayPlan Plan(DateOnly date, SleepSettings? settings = null, DayChange? change = null, IReadOnlyCollection<RoutineTask>? tasks = null)
	{
		var used = settings ?? Settings();
		var previous = date.AddDays(-1);
		return DayPlanner.Plan(new DayPlannerInput(
			date,
			used,
			EffectiveDay.Resolve(date, used.HoursOf(date.DayOfWeek), change),
			EffectiveDay.Resolve(previous, used.HoursOf(previous.DayOfWeek), null),
			tasks ?? [],
			Brussels));
	}

	/// <summary>
	/// Makes an open proposal of the given days.
	/// </summary>
	/// <param name="days">The days.</param>
	/// <param name="now">The moment of calculation.</param>
	/// <returns>The proposal.</returns>
	public static ScheduleProposal Proposal(IReadOnlyList<DayPlan> days, DateTimeOffset now) =>
		ScheduleProposal.Create(Account, new ProposalWindow(Brussels.Id, days, new ProposalInputs(1, "abc")), now);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Gives the usual hours of a weekday.
	/// </summary>
	/// <param name="day">The weekday.</param>
	/// <returns>The hours.</returns>
	private static WorkHours Usual(DayOfWeek day) => day is DayOfWeek.Saturday or DayOfWeek.Sunday
		? new WorkHours(day, WorkLocation.None, null, null)
		: new WorkHours(day, WorkLocation.OnSite, new TimeOnly(9, 0), new TimeOnly(17, 0));
	#endregion
}
