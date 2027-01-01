namespace Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists the features a person can switch on and off independently. All start off. Values are stored, so new
///               ones are only appended.
/// </summary>
public enum VeyraFeature
{
	/// <summary>
	/// Sleep planning and wake alarms.
	/// </summary>
	Sleep = 0,

	/// <summary>
	/// Morning and evening routines.
	/// </summary>
	Routines = 1,

	/// <summary>
	/// Weekly meal plans.
	/// </summary>
	Meals = 2,

	/// <summary>
	/// Food logging and nutrition progress.
	/// </summary>
	FoodTracking = 3,

	/// <summary>
	/// Water targets, logs and reminders.
	/// </summary>
	Hydration = 4,

	/// <summary>
	/// Activity plans and logs.
	/// </summary>
	Activity = 5,

	/// <summary>
	/// Profile, weight history and health targets.
	/// </summary>
	HealthProfile = 6,

	/// <summary>
	/// Professional check-ins and dietitian guidance.
	/// </summary>
	ProfessionalGuidance = 7,

	/// <summary>
	/// Supplement and medicine tracking.
	/// </summary>
	Supplements = 8,

	/// <summary>
	/// Pantry stock.
	/// </summary>
	Pantry = 9,

	/// <summary>
	/// Shopping lists, trips and prices.
	/// </summary>
	Shopping = 10,

	/// <summary>
	/// Imports from Health Connect.
	/// </summary>
	HealthConnect = 11,

	/// <summary>
	/// Reminders near a store.
	/// </summary>
	LocationReminders = 12,
}
