namespace Veyra.Application.Features.Scheduling;

using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows one routine task of the confirmed plan.
/// </summary>
/// <param name="StableId">The identifier to check off.</param>
/// <param name="Date">The plan date.</param>
/// <param name="TaskId">The routine task.</param>
/// <param name="Name">The name.</param>
/// <param name="StartAtUtc">The planned start.</param>
/// <param name="DurationMinutes">The duration.</param>
/// <param name="Placement">The part of the day.</param>
/// <param name="IsRequired">Whether it may never be dropped.</param>
/// <param name="CompletedAtUtc">When it was checked off.</param>
public sealed record OccurrenceView(
	Guid StableId,
	DateOnly Date,
	Guid TaskId,
	string Name,
	DateTimeOffset StartAtUtc,
	int DurationMinutes,
	DayPart Placement,
	bool IsRequired,
	DateTimeOffset? CompletedAtUtc)
{
	#region Factory Methods
	/// <summary>
	/// Describes an occurrence.
	/// </summary>
	/// <param name="task">The record to describe.</param>
	/// <returns>The view.</returns>
	public static OccurrenceView From(TaskOccurrence task) => new(task.StableId, task.Date, task.TaskId, task.Name, task.StartAtUtc, task.DurationMinutes, task.Placement, task.IsRequired, task.CompletedAtUtc);
	#endregion
}
