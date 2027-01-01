namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows one routine task.
/// </summary>
/// <param name="Id">The identifier of the routine task.</param>
/// <param name="Name">What the routine is called.</param>
/// <param name="Category">The group.</param>
/// <param name="DurationMinutes">The minutes it takes.</param>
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
	int Position);
