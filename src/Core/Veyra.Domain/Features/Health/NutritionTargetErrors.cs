namespace Veyra.Domain.Features.Health;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Failures of nutrition targets.
/// </summary>
public static class NutritionTargetErrors
{
	#region Static Instances
	/// <summary>
	/// The target does not exist.
	/// </summary>
	public static readonly Error NotFound = new("Health.Target.NotFound", "The target does not exist.");

	/// <summary>
	/// The target was already decided.
	/// </summary>
	public static readonly Error NotProposed = new("Health.Target.NotProposed", "The target was already decided.");

	/// <summary>
	/// The inputs changed since the proposal; make a new one.
	/// </summary>
	public static readonly Error InputsChanged = new("Health.Target.InputsChanged", "The inputs changed since the proposal; make a new one.");

	/// <summary>
	/// No automatic target is offered; consult a professional.
	/// </summary>
	public static readonly Error Ineligible = new("Health.Target.Ineligible", "No automatic target is offered; consult a professional.");

	/// <summary>
	/// The goal cannot be met within the limits.
	/// </summary>
	public static readonly Error Infeasible = new("Health.Target.Infeasible", "The goal cannot be met within the limits.");
	#endregion
}
