namespace Veyra.Domain.Features.Routines;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Groups routine tasks. Values are stored, so new ones are only appended.
/// </summary>
public enum RoutineCategory
{
	/// <summary>
	/// Washing and care.
	/// </summary>
	Hygiene = 0,

	/// <summary>
	/// Eating and drinking.
	/// </summary>
	Meal = 1,

	/// <summary>
	/// Getting things ready.
	/// </summary>
	Preparation = 2,

	/// <summary>
	/// Physical movement.
	/// </summary>
	Movement = 3,

	/// <summary>
	/// Chores.
	/// </summary>
	Household = 4,

	/// <summary>
	/// Anything else.
	/// </summary>
	Other = 5,
}
