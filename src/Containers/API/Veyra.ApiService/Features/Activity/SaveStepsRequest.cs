namespace Veyra.ApiService.Features.Activity;

using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the steps of a day.
/// </summary>
public sealed record SaveStepsRequest
{
	#region Properties
	/// <summary>
	/// Gets the count.
	/// </summary>
	[Required]
	public required int Steps { get; init; }

	/// <summary>
	/// Gets the source.
	/// </summary>
	[Required]
	public required MeasurementSource Source { get; init; }

	/// <summary>
	/// Gets the identifier at the source.
	/// </summary>
	public string? SourceId { get; init; }
	#endregion
}
