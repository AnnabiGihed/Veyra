namespace Veyra.Application.Features.HealthConnect;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : A weight read from Health Connect.
/// </summary>
/// <param name="Date">The date.</param>
/// <param name="WeightKg">The weight.</param>
/// <param name="SourceId">The identifier at the source.</param>
public sealed record ImportedWeight(
	DateOnly Date,
	decimal WeightKg,
	string SourceId);
