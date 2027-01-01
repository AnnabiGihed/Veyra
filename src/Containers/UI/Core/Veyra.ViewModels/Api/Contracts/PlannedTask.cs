namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Places a routine task at an instant. It is a snapshot, so it keeps the name the task had.
/// </summary>
/// <param name="TaskId">The identifier of the routine task.</param>
/// <param name="Name">The name of the task.</param>
/// <param name="StartAtUtc">The planned start.</param>
/// <param name="DurationMinutes">The minutes it takes.</param>
/// <param name="Placement">The part of the day.</param>
/// <param name="IsRequired">Whether it may never be dropped.</param>
/// <param name="DependsOnTaskId">The task that must be done first, or null.</param>
public sealed record PlannedTask(
	Guid TaskId,
	string Name,
	DateTimeOffset StartAtUtc,
	int DurationMinutes,
	DayPart Placement,
	bool IsRequired,
	Guid? DependsOnTaskId);
