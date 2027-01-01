namespace Veyra.Application.Features.Today;

using Veyra.Application.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows the routines on Today.
/// </summary>
/// <param name="Tasks">The tasks of the date.</param>
/// <param name="EmptyReason">Why there is nothing, or null.</param>
public sealed record TodayRoutines(IReadOnlyList<OccurrenceView> Tasks, string? EmptyReason);
