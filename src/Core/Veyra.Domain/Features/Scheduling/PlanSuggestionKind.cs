namespace Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names a way out of a conflict. Values are stored in plans.
/// </summary>
public enum PlanSuggestionKind
{
	/// <summary>
	/// Move one optional or flexible task to the other part of the day.
	/// </summary>
	MoveTask = 0,

	/// <summary>
	/// Drop the optional tasks of the crowded part of the day.
	/// </summary>
	DropOptionalTasks = 1,

	/// <summary>
	/// Keep the plan as it is.
	/// </summary>
	KeepAsIs = 2,
}
