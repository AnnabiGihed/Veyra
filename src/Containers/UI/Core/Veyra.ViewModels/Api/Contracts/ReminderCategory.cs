namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Groups the reminders a person can switch separately. Values are stored, so new ones are only appended. Wake
///               alarms are not a category: they never pass through the reminder planner.
/// </summary>
public enum ReminderCategory
{
	/// <summary>
	/// A routine task.
	/// </summary>
	Routine = 0,

	/// <summary>
	/// Drinking water.
	/// </summary>
	Water = 1,

	/// <summary>
	/// Cooking or eating a meal.
	/// </summary>
	Meal = 2,

	/// <summary>
	/// A planned activity.
	/// </summary>
	Activity = 3,

	/// <summary>
	/// A supplement or medicine.
	/// </summary>
	Supplement = 4,

	/// <summary>
	/// The shopping trip.
	/// </summary>
	Shopping = 5,

	/// <summary>
	/// Weighing.
	/// </summary>
	WeighIn = 6,

	/// <summary>
	/// A health check-in question.
	/// </summary>
	CheckIn = 7,
}
