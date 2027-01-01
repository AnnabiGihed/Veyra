namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Groups routine tasks. Values are stored, so new ones are only appended.
/// </summary>
public enum RoutineCategory
{
	/// <summary>
	/// Washing and personal care.
	/// </summary>
	Hygiene = 0,

	/// <summary>
	/// Eating or making food.
	/// </summary>
	Meal = 1,

	/// <summary>
	/// Getting ready for the next day or for leaving.
	/// </summary>
	Preparation = 2,

	/// <summary>
	/// Moving or exercise.
	/// </summary>
	Movement = 3,

	/// <summary>
	/// Chores at home.
	/// </summary>
	Household = 4,

	/// <summary>
	/// Anything else.
	/// </summary>
	Other = 5,
}
