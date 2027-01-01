namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names a limit that a day cannot keep. The planner reports it and never shortens sleep. Values are stored in
///               plans.
/// </summary>
public enum PlanConflict
{
	/// <summary>
	/// The wake time needed is earlier than the person allows.
	/// </summary>
	EarliestWakeExceeded = 0,

	/// <summary>
	/// The bedtime needed is later than the person allows.
	/// </summary>
	LatestBedtimeExceeded = 1,

	/// <summary>
	/// The evening routines do not fit before bedtime.
	/// </summary>
	EveningOverlap = 2,
}
