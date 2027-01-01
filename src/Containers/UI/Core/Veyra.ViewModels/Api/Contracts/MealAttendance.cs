namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names what happens at a meal.
/// </summary>
public enum MealAttendance
{
	/// <summary>
	/// The meal is cooked at home.
	/// </summary>
	Cooking = 0,

	/// <summary>
	/// The meal is eaten elsewhere.
	/// </summary>
	EatingOut = 1,

	/// <summary>
	/// No meal is eaten.
	/// </summary>
	Skipped = 2,
}
