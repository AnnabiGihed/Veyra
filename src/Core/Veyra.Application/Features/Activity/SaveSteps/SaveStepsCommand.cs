namespace Veyra.Application.Features.Activity.SaveSteps;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records the steps of a day.
/// </summary>
/// <param name="Date">The day.</param>
/// <param name="Steps">The count.</param>
/// <param name="Source">The source.</param>
/// <param name="SourceId">The identifier at the source.</param>
public sealed record SaveStepsCommand(
	DateOnly Date,
	int Steps,
	MeasurementSource Source,
	string? SourceId) : ICommand<StepsView>;
