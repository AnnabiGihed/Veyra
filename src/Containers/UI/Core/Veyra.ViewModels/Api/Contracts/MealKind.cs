namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names a meal of the day, in the order of the day.
/// </summary>
public enum MealKind
{
	/// <summary>
	/// The first meal of the day.
	/// </summary>
	Breakfast = 0,

	/// <summary>
	/// The midday meal.
	/// </summary>
	Lunch = 1,

	/// <summary>
	/// The evening meal.
	/// </summary>
	Dinner = 2,

	/// <summary>
	/// A small meal between the others.
	/// </summary>
	Snack = 3,
}
