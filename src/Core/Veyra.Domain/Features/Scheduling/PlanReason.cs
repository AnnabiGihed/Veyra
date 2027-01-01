namespace Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Explains by code why a day was planned as it was. Values are stored in plans, so new ones are only appended.
/// </summary>
public enum PlanReason
{
	/// <summary>
	/// Usual or changed work at the workplace.
	/// </summary>
	OnSiteWork = 0,

	/// <summary>
	/// Usual or changed work from home.
	/// </summary>
	RemoteWork = 1,

	/// <summary>
	/// A day without work.
	/// </summary>
	FreeDay = 2,

	/// <summary>
	/// A legal holiday.
	/// </summary>
	Holiday = 3,

	/// <summary>
	/// Leave.
	/// </summary>
	Leave = 4,

	/// <summary>
	/// Illness.
	/// </summary>
	Sick = 5,

	/// <summary>
	/// Off work.
	/// </summary>
	OffWork = 6,

	/// <summary>
	/// An earlier start.
	/// </summary>
	EarlyStart = 7,

	/// <summary>
	/// A later start.
	/// </summary>
	LateStart = 8,

	/// <summary>
	/// A longer commute.
	/// </summary>
	Disruption = 9,

	/// <summary>
	/// Work on a holiday.
	/// </summary>
	WorkOnHoliday = 10,

	/// <summary>
	/// The day has no alarm.
	/// </summary>
	NoAlarm = 11,

	/// <summary>
	/// Required tasks of the weekday have no place, because the day has no wake time.
	/// </summary>
	RequiredTasksNotPlanned = 12,
}
