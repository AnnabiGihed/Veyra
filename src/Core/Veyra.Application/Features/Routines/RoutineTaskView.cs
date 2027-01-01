namespace Veyra.Application.Features.Routines;

using Veyra.Domain.Features.Routines;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows one routine task.
/// </summary>
/// <param name="Id">The identifier of the routine task.</param>
/// <param name="Name">The name.</param>
/// <param name="Category">The group.</param>
/// <param name="DurationMinutes">The duration.</param>
/// <param name="IsRequired">Whether it may never be dropped.</param>
/// <param name="Placement">When it may be done.</param>
/// <param name="Days">The weekdays.</param>
/// <param name="DependsOnId">The task done first.</param>
/// <param name="Position">The place in the order.</param>
public sealed record RoutineTaskView(
	Guid Id,
	string Name,
	RoutineCategory Category,
	int DurationMinutes,
	bool IsRequired,
	RoutinePlacement Placement,
	IReadOnlyList<DayOfWeek> Days,
	Guid? DependsOnId,
	int Position)
{
	#region Factory Methods
	/// <summary>
	/// Describes a task.
	/// </summary>
	/// <param name="task">The record to describe.</param>
	/// <returns>The view.</returns>
	public static RoutineTaskView From(RoutineTask task) => new(task.Id.Value, task.Name, task.Category, task.DurationMinutes, task.IsRequired, task.Placement, task.Days.ToDays(), task.DependsOnId?.Value, task.Position);
	#endregion
}
