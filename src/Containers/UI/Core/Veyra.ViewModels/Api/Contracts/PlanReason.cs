namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Explains by code why a day was planned as it was. Values are stored in plans, so new ones are only appended.
/// </summary>
public enum PlanReason
{
	/// <summary>
	/// A day of work at the workplace.
	/// </summary>
	OnSiteWork = 0,

	/// <summary>
	/// A day of work at home.
	/// </summary>
	RemoteWork = 1,

	/// <summary>
	/// A day without work.
	/// </summary>
	FreeDay = 2,

	/// <summary>
	/// A Belgian public holiday.
	/// </summary>
	Holiday = 3,

	/// <summary>
	/// A day of holiday the person entered.
	/// </summary>
	Leave = 4,

	/// <summary>
	/// A day ill.
	/// </summary>
	Sick = 5,

	/// <summary>
	/// A day without work for another reason.
	/// </summary>
	OffWork = 6,

	/// <summary>
	/// Work starts earlier than usual.
	/// </summary>
	EarlyStart = 7,

	/// <summary>
	/// Work starts later than usual.
	/// </summary>
	LateStart = 8,

	/// <summary>
	/// Travel takes longer than usual.
	/// </summary>
	Disruption = 9,

	/// <summary>
	/// Work on a public holiday.
	/// </summary>
	WorkOnHoliday = 10,

	/// <summary>
	/// No wake alarm is needed.
	/// </summary>
	NoAlarm = 11,

	/// <summary>
	/// Some required routines do not fit in the day.
	/// </summary>
	RequiredTasksNotPlanned = 12,
}
