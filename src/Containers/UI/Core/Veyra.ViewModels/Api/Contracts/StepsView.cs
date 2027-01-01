namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The steps of a day.
/// </summary>
/// <param name="Date">The day.</param>
/// <param name="Steps">The count.</param>
/// <param name="Source">Whether the steps were typed in or imported from a device.</param>
public sealed record StepsView(
	DateOnly Date,
	int Steps,
	MeasurementSource Source);
