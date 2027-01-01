namespace Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names a limit that a day cannot keep. The planner reports it and never shortens sleep. Values are stored in
///               plans.
/// </summary>
public enum PlanConflict
{
	/// <summary>
	/// The wake time is before the earliest wake.
	/// </summary>
	EarliestWakeExceeded = 0,

	/// <summary>
	/// Lights-out is after the latest bedtime.
	/// </summary>
	LatestBedtimeExceeded = 1,

	/// <summary>
	/// The evening routine would start before the person is home from work.
	/// </summary>
	EveningOverlap = 2,
}
