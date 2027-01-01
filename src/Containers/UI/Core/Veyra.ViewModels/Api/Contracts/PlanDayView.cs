namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows one date of the confirmed plan.
/// </summary>
/// <param name="Revision">The revision of the plan this day comes from.</param>
/// <param name="Day">The planned day.</param>
/// <param name="Alarm">The wake alarm, or <see langword="null"/> when the day has none.</param>
/// <param name="Tasks">The routine tasks; empty while routines are off.</param>
public sealed record PlanDayView(
	int Revision,
	DayPlan Day,
	AlarmView? Alarm,
	IReadOnlyList<OccurrenceView> Tasks);
