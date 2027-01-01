namespace Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes one planned day. It is stored as a snapshot, so its values never change with later settings.
/// </summary>
public sealed record DayPlan
{
	#region Properties
	/// <summary>
	/// Gets the plan date.
	/// </summary>
	public required DateOnly Date { get; init; }

	/// <summary>
	/// Gets the local wake time, or <see langword="null"/> on a day without alarm.
	/// </summary>
	public TimeOnly? WakeLocal { get; init; }

	/// <summary>
	/// Gets the wake instant; it is authoritative for the alarm.
	/// </summary>
	public DateTimeOffset? WakeAtUtc { get; init; }

	/// <summary>
	/// Gets the effect of a clock change on the wake time.
	/// </summary>
	public ClockChange ClockChange { get; init; }

	/// <summary>
	/// Gets the planned lights-out.
	/// </summary>
	public DateTimeOffset? LightsOutAtUtc { get; init; }

	/// <summary>
	/// Gets the start of the quiet time before lights-out.
	/// </summary>
	public DateTimeOffset? WindDownAtUtc { get; init; }

	/// <summary>
	/// Gets the departure for work on site.
	/// </summary>
	public DateTimeOffset? LeaveAtUtc { get; init; }

	/// <summary>
	/// Gets the start of work.
	/// </summary>
	public DateTimeOffset? WorkStartAtUtc { get; init; }

	/// <summary>
	/// Gets the commute in minutes, including a disruption; zero without commute.
	/// </summary>
	public int CommuteMinutes { get; init; }

	/// <summary>
	/// Gets the planned sleep in minutes; zero without alarm.
	/// </summary>
	public int SleepMinutes { get; init; }

	/// <summary>
	/// Gets the spare minutes between the last morning task and departure.
	/// </summary>
	public int MorningSlackMinutes { get; init; }

	/// <summary>
	/// Gets the tasks in the order in which they happen.
	/// </summary>
	public IReadOnlyList<PlannedTask> Tasks { get; init; } = [];

	/// <summary>
	/// Gets the reasons for the plan.
	/// </summary>
	public IReadOnlyList<PlanReason> Reasons { get; init; } = [];

	/// <summary>
	/// Gets the limits the day cannot keep.
	/// </summary>
	public IReadOnlyList<PlanConflict> Conflicts { get; init; } = [];

	/// <summary>
	/// Gets the ways out of the conflicts.
	/// </summary>
	public IReadOnlyList<PlanSuggestion> Suggestions { get; init; } = [];
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Gives the day without anything that shows the routines, for a person who switched them off.
	/// </summary>
	/// <returns>The day without tasks, task reasons and task suggestions.</returns>
	public DayPlan WithoutRoutines() => this with
	{
		Tasks = [],
		Reasons = [.. Reasons.Where(reason => reason != PlanReason.RequiredTasksNotPlanned)],
		Suggestions = [.. Suggestions.Where(suggestion => suggestion.Kind == PlanSuggestionKind.KeepAsIs)],
	};
	#endregion
}
