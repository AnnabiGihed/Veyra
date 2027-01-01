namespace Veyra.Application.Features.Scheduling;

using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows one date of the confirmed plan.
/// </summary>
/// <param name="Revision">The revision.</param>
/// <param name="Day">The planned day.</param>
/// <param name="Alarm">The alarm of the date.</param>
/// <param name="Tasks">The routine tasks; empty while routines are off.</param>
public sealed record PlanDayView(
	int Revision,
	DayPlan Day,
	AlarmView? Alarm,
	IReadOnlyList<OccurrenceView> Tasks);
