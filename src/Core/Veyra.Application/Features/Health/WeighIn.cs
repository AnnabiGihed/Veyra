namespace Veyra.Application.Features.Health;

using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries what a person or a source measured.
/// </summary>
/// <param name="Date">The date of the measurement.</param>
/// <param name="WeightKg">The weight in kilograms.</param>
/// <param name="Source">The source.</param>
/// <param name="SourceId">The identifier at the source.</param>
public sealed record WeighIn(
	DateOnly Date,
	decimal WeightKg,
	MeasurementSource Source,
	string? SourceId);
