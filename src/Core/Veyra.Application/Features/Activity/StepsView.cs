namespace Veyra.Application.Features.Activity;

using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The steps of a day.
/// </summary>
/// <param name="Date">The day.</param>
/// <param name="Steps">The count.</param>
/// <param name="Source">The source.</param>
public sealed record StepsView(
	DateOnly Date,
	int Steps,
	MeasurementSource Source);
