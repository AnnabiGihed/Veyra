namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : A weight read from Health Connect.
/// </summary>
/// <param name="Date">The day of the weighing.</param>
/// <param name="WeightKg">Body weight in kilograms.</param>
/// <param name="SourceId">The identifier at the source.</param>
public sealed record ImportedWeight(
	DateOnly Date,
	decimal WeightKg,
	string SourceId);
