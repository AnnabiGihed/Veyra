namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names where a plan revision stands.
/// </summary>
public enum MealPlanStatus
{
	/// <summary>
	/// Suggested, not yet accepted by the person.
	/// </summary>
	Proposed = 0,

	/// <summary>
	/// Accepted; it drives shopping and today.
	/// </summary>
	Active = 1,

	/// <summary>
	/// Replaced by a newer plan.
	/// </summary>
	Superseded = 2,
}
