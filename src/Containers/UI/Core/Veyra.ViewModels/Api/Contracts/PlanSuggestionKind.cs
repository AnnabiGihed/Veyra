namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names a way out of a conflict. Values are stored in plans.
/// </summary>
public enum PlanSuggestionKind
{
	/// <summary>
	/// Do a routine at another part of the day.
	/// </summary>
	MoveTask = 0,

	/// <summary>
	/// Leave out routines that are not required.
	/// </summary>
	DropOptionalTasks = 1,

	/// <summary>
	/// Accept the plan with its conflict.
	/// </summary>
	KeepAsIs = 2,
}
