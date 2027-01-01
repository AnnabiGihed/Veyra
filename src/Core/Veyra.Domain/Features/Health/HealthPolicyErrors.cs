namespace Veyra.Domain.Features.Health;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Failures of the health policy gate.
/// </summary>
public static class HealthPolicyErrors
{
	#region Static Instances
	/// <summary>
	/// Health calculations are not yet approved, so no value is given.
	/// </summary>
	public static readonly Error NotApproved = new("Health.Policy.NotApproved", "Health calculations are not yet approved, so no value is given.");
	#endregion
}
