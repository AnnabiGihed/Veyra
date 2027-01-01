namespace Veyra.Domain.Features.Scheduling;

using Veyra.Domain.Features.Routines;
using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries everything the planner needs for one date.
/// </summary>
/// <param name="Date">The plan date.</param>
/// <param name="Settings">The sleep and work settings.</param>
/// <param name="Day">The work of the date.</param>
/// <param name="PreviousDay">The work of the date before, on whose evening the evening routine runs.</param>
/// <param name="Tasks">The active routine tasks; empty when routines are off.</param>
/// <param name="Zone">The home zone.</param>
public sealed record DayPlannerInput(
	DateOnly Date,
	SleepSettings Settings,
	EffectiveDay Day,
	EffectiveDay PreviousDay,
	IReadOnlyCollection<RoutineTask> Tasks,
	TimeZoneInfo Zone);
