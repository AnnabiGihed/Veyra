namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a weight.
/// </summary>
/// <param name="Date">The date of the measurement.</param>
/// <param name="WeightKg">Body weight in kilograms.</param>
/// <param name="Source">Whether it was typed in or imported from a device.</param>
/// <param name="SourceId">The identifier at the source.</param>
/// <param name="OperationId">The identifier the client gave this action.</param>
/// <param name="RecordedAtUtc">When the client recorded the action.</param>
public sealed record LogWeightRequest(
	DateOnly Date,
	decimal WeightKg,
	MeasurementSource Source,
	string? SourceId,
	Guid OperationId,
	DateTimeOffset RecordedAtUtc);
