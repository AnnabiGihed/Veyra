namespace Veyra.Application.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives the phone the alarms that are still to ring.
/// </summary>
/// <param name="Revision">The revision in force; zero without a plan.</param>
/// <param name="Alarms">The future alarms in order.</param>
public sealed record AlarmSchedule(
	int Revision,
	IReadOnlyList<AlarmView> Alarms);
