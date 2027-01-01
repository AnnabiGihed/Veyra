namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes one planned day. It is stored as a snapshot, so its values never change with later settings.
/// </summary>
/// <param name="Date">The plan date.</param>
/// <param name="WakeLocal">The local wake time, or null on a day without alarm.</param>
/// <param name="WakeAtUtc">The wake instant; it is authoritative for the alarm.</param>
/// <param name="ClockChange">The effect of a clock change on the wake time.</param>
/// <param name="LightsOutAtUtc">The planned lights-out.</param>
/// <param name="WindDownAtUtc">The start of the quiet time before lights-out.</param>
/// <param name="LeaveAtUtc">The departure for work on site.</param>
/// <param name="WorkStartAtUtc">When work begins that day, or <see langword="null"/> on a free day.</param>
/// <param name="CommuteMinutes">The commute in minutes, including a disruption; zero without commute.</param>
/// <param name="SleepMinutes">The planned sleep in minutes; zero without alarm.</param>
/// <param name="MorningSlackMinutes">The spare minutes between the last morning task and departure.</param>
/// <param name="Tasks">The tasks in the order in which they happen.</param>
/// <param name="Reasons">The reasons for the plan.</param>
/// <param name="Conflicts">The limits the day cannot keep.</param>
/// <param name="Suggestions">The ways out of the conflicts.</param>
public sealed record DayPlan(
	DateOnly Date,
	TimeOnly? WakeLocal,
	DateTimeOffset? WakeAtUtc,
	ClockChange ClockChange,
	DateTimeOffset? LightsOutAtUtc,
	DateTimeOffset? WindDownAtUtc,
	DateTimeOffset? LeaveAtUtc,
	DateTimeOffset? WorkStartAtUtc,
	int CommuteMinutes,
	int SleepMinutes,
	int MorningSlackMinutes,
	IReadOnlyList<PlannedTask> Tasks,
	IReadOnlyList<PlanReason> Reasons,
	IReadOnlyList<PlanConflict> Conflicts,
	IReadOnlyList<PlanSuggestion> Suggestions);
