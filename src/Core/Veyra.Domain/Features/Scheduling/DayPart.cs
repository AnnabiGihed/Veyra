namespace Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says where the planner put a task. Values are stored.
/// </summary>
public enum DayPart
{
	/// <summary>
	/// After waking on the plan date.
	/// </summary>
	Morning = 0,

	/// <summary>
	/// The evening before the plan date.
	/// </summary>
	Evening = 1,
}
