namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The direction of a weight goal.
/// </summary>
public enum WeightGoalKind
{
	/// <summary>
	/// Aim to lose weight.
	/// </summary>
	Lose = 0,

	/// <summary>
	/// Aim to stay at the same weight.
	/// </summary>
	Maintain = 1,

	/// <summary>
	/// Aim to gain weight.
	/// </summary>
	Gain = 2,
}
