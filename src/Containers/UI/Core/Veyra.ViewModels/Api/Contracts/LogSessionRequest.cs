namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a done activity.
/// </summary>
/// <param name="Kind">The sport or movement done.</param>
/// <param name="Minutes">The duration.</param>
/// <param name="StartedAtUtc">When the session began.</param>
/// <param name="Source">Whether it was typed in or imported from a device.</param>
/// <param name="SourceId">The identifier at the source.</param>
/// <param name="PlanId">The slot it fulfils.</param>
/// <param name="OperationId">The identifier the client gave this action.</param>
/// <param name="RecordedAtUtc">When the client recorded the action.</param>
/// <param name="Exercises">The gym exercises of a strength workout.</param>
public sealed record LogSessionRequest(
	ActivityKind Kind,
	int Minutes,
	DateTimeOffset StartedAtUtc,
	MeasurementSource Source,
	string? SourceId,
	Guid? PlanId,
	Guid OperationId,
	DateTimeOffset RecordedAtUtc,
	IReadOnlyList<DoneExercise>? Exercises = null);
