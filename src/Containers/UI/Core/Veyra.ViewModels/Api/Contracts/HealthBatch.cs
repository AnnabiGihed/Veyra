namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The records of one import.
/// </summary>
/// <param name="Weights">The weighings read from the phone.</param>
/// <param name="Sleep">The nights.</param>
/// <param name="Activities">The exercise sessions read from the phone.</param>
/// <param name="Steps">The step counts.</param>
/// <param name="Count">The number of records.</param>
public sealed record HealthBatch(
	IReadOnlyList<ImportedWeight> Weights,
	IReadOnlyList<ImportedSleep> Sleep,
	IReadOnlyList<ImportedActivity> Activities,
	IReadOnlyList<ImportedSteps> Steps,
	int Count);
