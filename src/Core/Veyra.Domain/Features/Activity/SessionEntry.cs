namespace Veyra.Domain.Features.Activity;

using System;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : What is recorded about a done activity.
/// </summary>
/// <param name="Date">The local date.</param>
/// <param name="Kind">The kind.</param>
/// <param name="Minutes">The duration.</param>
/// <param name="StartedAtUtc">The start.</param>
/// <param name="Source">Where it came from.</param>
/// <param name="SourceId">The identifier at the source.</param>
/// <param name="PlanId">The planned slot it fulfils.</param>
/// <param name="Exercises">The exercises done in the gym; null when none were recorded.</param>
public sealed record SessionEntry(
	DateOnly Date,
	ActivityKind Kind,
	int Minutes,
	DateTimeOffset StartedAtUtc,
	MeasurementSource Source,
	string? SourceId,
	ActivityPlanId? PlanId,
	IReadOnlyList<DoneExercise>? Exercises = null);
