namespace Veyra.ApiService.Features.Routines;

using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Routines;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the details of a routine task.
/// </summary>
public sealed record RoutineTaskRequest
{
	#region Properties
	/// <summary>
	/// Gets the name.
	/// </summary>
	[Required]
	public required string Name { get; init; }

	/// <summary>
	/// Gets the group.
	/// </summary>
	[Required]
	public required RoutineCategory Category { get; init; }

	/// <summary>
	/// Gets the duration.
	/// </summary>
	[Required]
	public required int DurationMinutes { get; init; }

	/// <summary>
	/// Gets a value indicating whether it may never be dropped.
	/// </summary>
	[Required]
	public required bool IsRequired { get; init; }

	/// <summary>
	/// Gets when it may be done.
	/// </summary>
	[Required]
	public required RoutinePlacement Placement { get; init; }

	/// <summary>
	/// Gets the weekdays.
	/// </summary>
	[Required]
	public required IReadOnlyList<DayOfWeek> Days { get; init; }

	/// <summary>
	/// Gets the task done first.
	/// </summary>
	public Guid? DependsOnId { get; init; }
	#endregion

	#region Public Methods
	/// <summary>
	/// Gives the details.
	/// </summary>
	/// <returns>The value; call it only after model validation, which guarantees the required values.</returns>
	public RoutineTaskDetails ToDetails() => new(
		Name,
		Category,
		DurationMinutes,
		IsRequired,
		Placement,
		Days.ToWeekdays(),
		DependsOnId is { } dependency ? new RoutineTaskId(dependency) : null);
	#endregion
}
