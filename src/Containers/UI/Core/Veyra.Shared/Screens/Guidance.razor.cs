namespace Veyra.Shared.Screens;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records and applies professional guidance.
/// </summary>
public partial class Guidance
{
	#region Private Helpers
	/// <summary>
	/// Describes the targets of a candidate, or the reasons why it has none.
	/// </summary>
	/// <param name="candidate">The candidate target.</param>
	/// <returns>The values, or the reasons separated by commas.</returns>
	private string Values(TargetCandidate candidate) => candidate.Values is { } values
		? F("Health.TargetValues", values.Kcal, values.ProteinGrams, values.WaterMl)
		: string.Join(", ", candidate.Reasons.Select(N));
	#endregion
}
