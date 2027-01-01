namespace Veyra.Application.Features.HealthConnect;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The records of one import.
/// </summary>
/// <param name="Weights">The weights.</param>
/// <param name="Sleep">The nights.</param>
/// <param name="Activities">The activities.</param>
/// <param name="Steps">The step counts.</param>
public sealed record HealthBatch(
	IReadOnlyList<ImportedWeight> Weights,
	IReadOnlyList<ImportedSleep> Sleep,
	IReadOnlyList<ImportedActivity> Activities,
	IReadOnlyList<ImportedSteps> Steps)
{
	#region Domain Behaviours
	/// <summary>
	/// Gets the number of records.
	/// </summary>
	public int Count => Weights.Count + Sleep.Count + Activities.Count + Steps.Count;
	#endregion
}
