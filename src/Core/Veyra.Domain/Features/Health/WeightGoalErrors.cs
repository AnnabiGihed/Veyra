namespace Veyra.Domain.Features.Health;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Failures of the weight goal.
/// </summary>
public static class WeightGoalErrors
{
	#region Static Instances
	/// <summary>
	/// No weight goal was set.
	/// </summary>
	public static readonly Error NotFound = new("Health.Goal.NotFound", "No weight goal was set.");

	/// <summary>
	/// The target weight does not match the direction of the goal.
	/// </summary>
	public static readonly Error DirectionInvalid = new("Health.Goal.DirectionInvalid", "The target weight does not match the direction of the goal.");

	/// <summary>
	/// The target date must lie in the future.
	/// </summary>
	public static readonly Error TargetDateInvalid = new("Health.Goal.TargetDateInvalid", "The target date must lie in the future.");

	/// <summary>
	/// The target weight must be between 30 and 300 kilograms.
	/// </summary>
	public static readonly Error TargetWeightInvalid = new("Health.Goal.TargetWeightInvalid", "The target weight must be between 30 and 300 kilograms.");

	/// <summary>
	/// The target weight is below the healthy lower boundary; consult a professional.
	/// </summary>
	public static readonly Error TooLow = new("Health.Goal.TooLow", "The target weight is below the healthy lower boundary; consult a professional.");
	#endregion
}
