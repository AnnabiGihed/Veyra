namespace Veyra.Domain.Features.Routines;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists the expected failures of routine tasks.
/// </summary>
public static class RoutineErrors
{
	#region Static Instances
	/// <summary>
	/// The account has no such task.
	/// </summary>
	public static readonly Error NotFound = new("Routines.Task.NotFound", "The routine task does not exist.");

	/// <summary>
	/// The details break a limit.
	/// </summary>
	public static readonly Error DetailsInvalid = new("Routines.Task.Invalid", "Give a name, a duration of 1 to 240 minutes and at least one weekday.");

	/// <summary>
	/// The account has the most tasks it may keep.
	/// </summary>
	public static readonly Error LimitReached = new("Routines.Task.LimitReached", "A routine holds at most 50 tasks.");

	/// <summary>
	/// The dependency is not a task of the routine.
	/// </summary>
	public static readonly Error DependencyMissing = new("Routines.Task.DependencyMissing", "The task it depends on does not exist.");

	/// <summary>
	/// The dependencies form a circle.
	/// </summary>
	public static readonly Error DependencyCycle = new("Routines.Task.DependencyCycle", "Tasks cannot depend on each other in a circle.");

	/// <summary>
	/// The dependency does not apply on every day of the task.
	/// </summary>
	public static readonly Error DependencyDays = new("Routines.Task.DependencyDays", "The task it depends on must apply on the same weekdays.");

	/// <summary>
	/// An evening task depends on a task of the following morning.
	/// </summary>
	public static readonly Error DependencyOrder = new("Routines.Task.DependencyOrder", "An evening task cannot depend on a morning task.");

	/// <summary>
	/// Other tasks depend on the task that is removed.
	/// </summary>
	public static readonly Error HasDependents = new("Routines.Task.HasDependents", "Other tasks depend on this one. Change them first.");

	/// <summary>
	/// The new order does not list every task once.
	/// </summary>
	public static readonly Error OrderIncomplete = new("Routines.Task.OrderIncomplete", "List every task of the routine exactly once.");
	#endregion
}
