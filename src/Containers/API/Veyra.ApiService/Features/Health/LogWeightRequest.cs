namespace Veyra.ApiService.Features.Health;

using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a weight.
/// </summary>
public sealed record LogWeightRequest
{
	#region Properties
	/// <summary>
	/// Gets the date of the measurement.
	/// </summary>
	[Required]
	public required DateOnly Date { get; init; }

	/// <summary>
	/// Gets the weight.
	/// </summary>
	[Required]
	public required decimal WeightKg { get; init; }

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
