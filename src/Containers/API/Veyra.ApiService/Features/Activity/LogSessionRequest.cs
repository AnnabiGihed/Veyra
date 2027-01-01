namespace Veyra.ApiService.Features.Activity;

using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Activity;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a done activity.
/// </summary>
public sealed record LogSessionRequest
{
	#region Properties
	/// <summary>
	/// Gets the kind.
	/// </summary>
	[Required]
	public required ActivityKind Kind { get; init; }

	/// <summary>
	/// Gets the duration.
	/// </summary>
	[Required]
	public required int Minutes { get; init; }

	/// <summary>
	/// Gets the start.
	/// </summary>
	[Required]
	public required DateTimeOffset StartedAtUtc { get; init; }

	/// <summary>
	/// Gets the source.
	/// </summary>
	[Required]
	public required MeasurementSource Source { get; init; }

	/// <summary>
	/// Gets the identifier at the source.
	/// </summary>
	public string? SourceId { get; init; }

	/// <summary>
	/// Gets the slot it fulfils.
	/// </summary>
	public Guid? PlanId { get; init; }

	/// <summary>
	/// Gets the exercises of a gym session; only for strength training typed in by hand.
	/// </summary>
	public IReadOnlyList<DoneExercise>? Exercises { get; init; }

	/// <summary>
	/// Gets the identifier the client gave this action.
	/// </summary>
	[Required]
	public required Guid OperationId { get; init; }

	/// <summary>
	/// Gets when the client recorded the action.
	/// </summary>
	[Required]
	public required DateTimeOffset RecordedAtUtc { get; init; }
	#endregion
}
