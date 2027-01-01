namespace Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The direction of a weight goal.
/// </summary>
public enum WeightGoalKind
{
	/// <summary>
	/// Lose weight.
	/// </summary>
	Lose = 0,

	/// <summary>
	/// Keep the weight.
	/// </summary>
	Maintain = 1,

	/// <summary>
	/// Gain weight.
	/// </summary>
	Gain = 2,
}
