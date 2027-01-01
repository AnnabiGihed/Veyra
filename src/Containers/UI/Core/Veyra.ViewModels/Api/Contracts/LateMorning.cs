namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Previews the rest of a morning for a person who runs late. It stores nothing and never moves an alarm.
/// </summary>
/// <param name="Date">The plan date.</param>
/// <param name="DroppedTasks">The optional tasks to leave out.</param>
/// <param name="RemainingTasks">The tasks still to do, required ones always included.</param>
/// <param name="ExpectedLeaveAtUtc">The expected departure, or null without commute.</param>
/// <param name="ExpectedArrivalAtUtc">The expected arrival at work, or null on a free day.</param>
/// <param name="IsOnTime">Whether the person still arrives before work starts.</param>
public sealed record LateMorning(
	DateOnly Date,
	IReadOnlyList<PlannedTask> DroppedTasks,
	IReadOnlyList<PlannedTask> RemainingTasks,
	DateTimeOffset? ExpectedLeaveAtUtc,
	DateTimeOffset? ExpectedArrivalAtUtc,
	bool IsOnTime);
