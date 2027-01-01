namespace Veyra.Application.Features.Activity;

using System.Text.Json.Serialization;
using Veyra.Domain.Features.Activity;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a finished activity as recorded on the phone or at a source.
/// </summary>
/// <param name="Kind">The kind.</param>
/// <param name="Minutes">The duration.</param>
/// <param name="StartedAtUtc">The start.</param>
/// <param name="Source">The source.</param>
/// <param name="SourceId">The identifier at the source.</param>
/// <param name="PlanId">The slot it fulfils.</param>
/// <param name="Exercises">
/// The exercises done in the gym; null when none were recorded. Null is not written, because the fingerprint of a repeated
/// operation is taken from this record and has to stay what it was before exercises existed.
/// </param>
public sealed record DoneActivity(
	ActivityKind Kind,
	int Minutes,
	DateTimeOffset StartedAtUtc,
	MeasurementSource Source,
	string? SourceId,
	Guid? PlanId,
	[property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<DoneExercise>? Exercises = null);
