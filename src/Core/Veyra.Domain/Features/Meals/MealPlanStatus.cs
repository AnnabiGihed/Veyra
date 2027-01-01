namespace Veyra.Domain.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names where a plan revision stands.
/// </summary>
public enum MealPlanStatus
{
	/// <summary>
	/// Waiting for confirmation.
	/// </summary>
	Proposed = 0,

	/// <summary>
	/// In force.
	/// </summary>
	Active = 1,

	/// <summary>
	/// Replaced.
	/// </summary>
	Superseded = 2,
}
