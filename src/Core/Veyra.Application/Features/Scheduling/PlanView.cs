namespace Veyra.Application.Features.Scheduling;

using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows the confirmed plan.
/// </summary>
/// <param name="Revision">The revision.</param>
/// <param name="ConfirmedAtUtc">The confirmation.</param>
/// <param name="FromDate">The first date.</param>
/// <param name="ToDate">The last date.</param>
/// <param name="Days">The planned days.</param>
/// <param name="Alarms">The alarms.</param>
/// <param name="Tasks">The routine tasks; empty while routines are off.</param>
public sealed record PlanView(
	int Revision,
	DateTimeOffset ConfirmedAtUtc,
	DateOnly FromDate,
	DateOnly ToDate,
	IReadOnlyList<DayPlan> Days,
	IReadOnlyList<AlarmView> Alarms,
	IReadOnlyList<OccurrenceView> Tasks)
{
	#region Factory Methods
	/// <summary>
	/// Describes a revision.
	/// </summary>
	/// <param name="plan">The revision.</param>
	/// <param name="withRoutines">Whether routine tasks are shown.</param>
	/// <returns>The view.</returns>
	public static PlanView From(SchedulePlan plan, bool withRoutines)
	{
		ArgumentNullException.ThrowIfNull(plan);
		return new PlanView(
			plan.Revision,
			plan.ConfirmedAtUtc,
			plan.FromDate,
			plan.ToDate,
			withRoutines ? plan.Days : [.. plan.Days.Select(day => day.WithoutRoutines())],
			[.. plan.Alarms.OrderBy(alarm => alarm.RingAtUtc).Select(AlarmView.From)],
			withRoutines ? [.. plan.Occurrences.OrderBy(task => task.StartAtUtc).Select(OccurrenceView.From)] : []);
	}
	#endregion
}
