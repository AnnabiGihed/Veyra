namespace Veyra.Application.Features.HealthConnect;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : A step count read from Health Connect.
/// </summary>
/// <param name="Date">The day.</param>
/// <param name="Steps">The count.</param>
/// <param name="SourceId">The identifier at the source.</param>
public sealed record ImportedSteps(
	DateOnly Date,
	int Steps,
	string SourceId);
