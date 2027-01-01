namespace Veyra.Domain.Features.Routines;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks the dependencies of a whole routine: no cycles, every dependency available on the same days, and no
///               task before the one it depends on.
/// </summary>
public static class RoutineDependencies
{
	#region Public Methods
	/// <summary>
	/// Checks the active tasks of one account.
	/// </summary>
	/// <param name="tasks">The active tasks.</param>
	/// <returns>Success, or a failure with a <see cref="RoutineErrors"/> code.</returns>
	public static Result Check(IReadOnlyCollection<RoutineTask> tasks)
	{
		ArgumentNullException.ThrowIfNull(tasks);
		var byId = tasks.ToDictionary(task => task.Id);
		foreach (var task in tasks.Where(task => task.DependsOnId is not null))
		{
			var error = FindError(task, byId);
			if (error is not null)
			{
				return Result.Failure(error, ResultExceptionType.ValidationError);
			}
		}

		return Result.Success();
	}

	/// <summary>
	/// Checks whether a task happens after waking: it is a morning task or depends on one.
	/// </summary>
	/// <param name="task">The routine task whose chain of dependencies is followed.</param>
	/// <param name="byId">The tasks by identifier, without cycles.</param>
	/// <returns><see langword="true"/> when the task belongs to the morning.</returns>
	public static bool IsBoundToMorning(RoutineTask task, IReadOnlyDictionary<RoutineTaskId, RoutineTask> byId)
	{
		ArgumentNullException.ThrowIfNull(task);
		ArgumentNullException.ThrowIfNull(byId);
		var visited = new HashSet<RoutineTaskId>();
		for (var current = task; current is not null && visited.Add(current.Id);)
		{
			if (current.Placement == RoutinePlacement.Morning)
			{
				return true;
			}

			current = current.DependsOnId is { } next ? byId.GetValueOrDefault(next) : null;
		}

		return false;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Finds the first rule that the dependency of a task breaks.
	/// </summary>
	/// <param name="task">A task with a dependency.</param>
	/// <param name="byId">The active tasks by identifier.</param>
	/// <returns>The failure, or <see langword="null"/>.</returns>
	private static Error? FindError(RoutineTask task, Dictionary<RoutineTaskId, RoutineTask> byId)
	{
		if (!byId.TryGetValue(task.DependsOnId!, out var dependency)) // The caller passes only tasks with a dependency.
		{
			return RoutineErrors.DependencyMissing;
		}

		if (HasCycle(task, byId))
		{
			return RoutineErrors.DependencyCycle;
		}

		if ((dependency.Days & task.Days) != task.Days)
		{
			return RoutineErrors.DependencyDays;
		}

		return task.Placement == RoutinePlacement.Evening && IsBoundToMorning(dependency, byId) ? RoutineErrors.DependencyOrder : null;
	}

	/// <summary>
	/// Follows the dependencies of a task.
	/// </summary>
	/// <param name="task">The routine task the cycle search starts from.</param>
	/// <param name="byId">The active tasks by identifier.</param>
	/// <returns><see langword="true"/> when the chain returns to a task it passed.</returns>
	private static bool HasCycle(RoutineTask task, Dictionary<RoutineTaskId, RoutineTask> byId)
	{
		var visited = new HashSet<RoutineTaskId> { task.Id };
		var next = task.DependsOnId;
		while (next is not null && byId.TryGetValue(next, out var current))
		{
			if (!visited.Add(current.Id))
			{
				return true;
			}

			next = current.DependsOnId;
		}

		return false;
	}
	#endregion
}
