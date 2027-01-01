namespace Veyra.Domain.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names what happens at a meal.
/// </summary>
public enum SlotState
{
	/// <summary>
	/// A recipe is planned.
	/// </summary>
	Planned = 0,

	/// <summary>
	/// Eaten elsewhere.
	/// </summary>
	EatingOut = 1,

	/// <summary>
	/// Left out.
	/// </summary>
	Skipped = 2,

	/// <summary>
	/// Nothing fits the rules.
	/// </summary>
	Infeasible = 3,
}
