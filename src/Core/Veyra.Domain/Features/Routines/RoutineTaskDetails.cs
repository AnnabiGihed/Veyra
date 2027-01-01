namespace Veyra.Domain.Features.Routines;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries what a person says about a routine task.
/// </summary>
/// <param name="Name">The name, 1 to 80 characters.</param>
/// <param name="Category">The group.</param>
/// <param name="DurationMinutes">The duration, 1 to 240 minutes.</param>
/// <param name="IsRequired">Whether the task may never be dropped.</param>
/// <param name="Placement">When the task may be done.</param>
/// <param name="Days">The weekdays of the plan dates on which it applies; an evening task runs the evening before.</param>
/// <param name="DependsOnId">The task that must be done first, or <see langword="null"/>.</param>
public sealed record RoutineTaskDetails(
	string Name,
	RoutineCategory Category,
	int DurationMinutes,
	bool IsRequired,
	RoutinePlacement Placement,
	Weekdays Days,
	RoutineTaskId? DependsOnId);
