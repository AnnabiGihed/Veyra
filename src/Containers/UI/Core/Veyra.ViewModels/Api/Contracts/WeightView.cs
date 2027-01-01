namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : A weight as the apps see it.
/// </summary>
/// <param name="Id">The identifier of the weight entry.</param>
/// <param name="Date">The day of the weighing.</param>
/// <param name="WeightKg">Body weight in kilograms.</param>
/// <param name="Source">Whether it was typed in or imported from a device.</param>
/// <param name="SourceId">The identifier at the source.</param>
public sealed record WeightView(
	Guid Id,
	DateOnly Date,
	decimal WeightKg,
	MeasurementSource Source,
	string? SourceId);
