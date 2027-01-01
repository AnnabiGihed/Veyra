namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows the confirmed plan.
/// </summary>
/// <param name="Revision">The revision number, raised by every confirmation.</param>
/// <param name="ConfirmedAtUtc">The confirmation.</param>
/// <param name="FromDate">The first date.</param>
/// <param name="ToDate">The last date.</param>
/// <param name="Days">The planned days.</param>
/// <param name="Alarms">The wake alarms the plan leads to.</param>
/// <param name="Tasks">The routine tasks; empty while routines are off.</param>
public sealed record PlanView(
	int Revision,
	DateTimeOffset ConfirmedAtUtc,
	DateOnly FromDate,
	DateOnly ToDate,
	IReadOnlyList<DayPlan> Days,
	IReadOnlyList<AlarmView> Alarms,
	IReadOnlyList<OccurrenceView> Tasks);
