namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the steps of a day.
/// </summary>
/// <param name="Steps">The count.</param>
/// <param name="Source">Whether the steps were typed in or imported from a device.</param>
/// <param name="SourceId">The identifier at the source.</param>
public sealed record SaveStepsRequest(
	int Steps,
	MeasurementSource Source,
	string? SourceId);
