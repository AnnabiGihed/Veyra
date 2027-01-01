namespace Veyra.Application.Features.Health;

using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : A weight goal as the apps see it.
/// </summary>
/// <param name="Kind">The direction.</param>
/// <param name="TargetWeightKg">The wanted weight.</param>
/// <param name="TargetDate">The wanted date.</param>
/// <param name="StartWeightKg">The weight at the start.</param>
/// <param name="StartedOn">The start.</param>
/// <param name="Version">The version.</param>
public sealed record WeightGoalView(
	WeightGoalKind Kind,
	decimal? TargetWeightKg,
	DateOnly? TargetDate,
	decimal StartWeightKg,
	DateOnly StartedOn,
	int Version)
{
	#region Factory Methods
	/// <summary>
	/// Builds the view of a goal.
	/// </summary>
	/// <param name="goal">The goal.</param>
	/// <returns>The view.</returns>
	public static WeightGoalView From(WeightGoal goal) => new(goal.Kind, goal.TargetWeightKg, goal.TargetDate, goal.StartWeightKg, goal.StartedOn, goal.Version);
	#endregion
}
