namespace Veyra.Shared.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows the health profile, weight, goal and targets, saying when rules were not reviewed.
/// </summary>
public partial class Health
{
	#region Private Helpers
	/// <summary>
	/// Lists weights close to the last one, because a weight changes little between two measurements.
	/// </summary>
	/// <returns>The weights in kilograms, from low to high.</returns>
	private decimal[] NearWeights()
	{
		decimal[] differences = [-1, -0.5m, 0, 0.5m, 1];
		return [.. differences.Select(difference => Model.Weights[0].WeightKg + difference)];
	}
	#endregion
}
