namespace Veyra.ApiService.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names what happens at a meal.
/// </summary>
public enum MealAttendance
{
	/// <summary>
	/// Cooked at home.
	/// </summary>
	Cooking = 0,

	/// <summary>
	/// Eaten elsewhere.
	/// </summary>
	EatingOut = 1,

	/// <summary>
	/// Left out.
	/// </summary>
	Skipped = 2,
}
