namespace Veyra.Domain.Features.Scheduling;

using Veyra.Domain.Features.Routines;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Splits the tasks of a day into the evening before and the morning, each ordered so that no task precedes its
///               dependency.
/// </summary>
/// <param name="Morning">The tasks after waking.</param>
/// <param name="Evening">The tasks of the evening before.</param>
public sealed record RoutineSequence(IReadOnlyList<RoutineTask> Morning, IReadOnlyList<RoutineTask> Evening)
{
	#region Factory Methods
	/// <summary>
	/// Builds the sequence. A flexible task goes to the evening before to lighten the morning, unless it depends on a morning
	/// task.
	/// </summary>
	/// <param name="tasks">The tasks of the day.</param>
	/// <returns>The sequence.</returns>
	public static RoutineSequence Arrange(IReadOnlyCollection<RoutineTask> tasks)
	{
		ArgumentNullException.ThrowIfNull(tasks);
		var byId = tasks.ToDictionary(task => task.Id);
		var morning = tasks.Where(task => RoutineDependencies.IsBoundToMorning(task, byId)).ToList();
		return new RoutineSequence(Order(morning), Order([.. tasks.Except(morning)]));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Orders tasks by the chosen position, moving a task behind the dependency it has in the same part.
	/// </summary>
	/// <param name="tasks">The tasks of one part of the day.</param>
	/// <returns>The ordered tasks.</returns>
	private static List<RoutineTask> Order(List<RoutineTask> tasks)
	{
		var waiting = tasks.OrderBy(task => task.Position).ThenBy(task => task.Id.Value).ToList();
		var ordered = new List<RoutineTask>(waiting.Count);
		while (waiting.Count > 0)
		{
			var next = waiting.Find(task => waiting.TrueForAll(other => other.Id != task.DependsOnId)) ?? waiting[0];
			waiting.Remove(next);
			ordered.Add(next);
		}

		return ordered;
	}
	#endregion
}
