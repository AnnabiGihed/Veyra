namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names what happens at a meal.
/// </summary>
public enum SlotState
{
	/// <summary>
	/// A meal is planned.
	/// </summary>
	Planned = 0,

	/// <summary>
	/// The person eats elsewhere.
	/// </summary>
	EatingOut = 1,

	/// <summary>
	/// No meal is eaten.
	/// </summary>
	Skipped = 2,

	/// <summary>
	/// No recipe meets every limit.
	/// </summary>
	Infeasible = 3,
}
