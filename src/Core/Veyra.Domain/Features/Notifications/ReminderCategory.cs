namespace Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Groups the reminders a person can switch separately. Values are stored, so new ones are only appended. Wake
///               alarms are not a category: they never pass through the reminder planner.
/// </summary>
public enum ReminderCategory
{
	/// <summary>
	/// A task of the confirmed routine.
	/// </summary>
	Routine = 0,

	/// <summary>
	/// A drink of water.
	/// </summary>
	Water = 1,

	/// <summary>
	/// A meal of the plan.
	/// </summary>
	Meal = 2,

	/// <summary>
	/// A planned activity.
	/// </summary>
	Activity = 3,

	/// <summary>
	/// A supplement or medicine dose.
	/// </summary>
	Supplement = 4,

	/// <summary>
	/// The shopping trip and its evening summary.
	/// </summary>
	Shopping = 5,

	/// <summary>
	/// The weekly weigh-in.
	/// </summary>
	WeighIn = 6,

	/// <summary>
	/// The optional check-in with a professional.
	/// </summary>
	CheckIn = 7,
}
