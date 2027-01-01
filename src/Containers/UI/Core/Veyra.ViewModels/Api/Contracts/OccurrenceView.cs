namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows one routine task of the confirmed plan.
/// </summary>
/// <param name="StableId">The identifier to check off.</param>
/// <param name="Date">The plan date.</param>
/// <param name="TaskId">The routine task.</param>
/// <param name="Name">What the routine is called.</param>
/// <param name="StartAtUtc">The planned start.</param>
/// <param name="DurationMinutes">The minutes it takes.</param>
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
	DateTimeOffset? CompletedAtUtc);
