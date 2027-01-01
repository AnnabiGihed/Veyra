namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists the features a person can switch on and off independently. All start off. Values are stored, so new
///               ones are only appended.
/// </summary>
public enum VeyraFeature
{
	/// <summary>
	/// Planning wake and bed times.
	/// </summary>
	Sleep = 0,

	/// <summary>
	/// Morning and evening routines.
	/// </summary>
	Routines = 1,

	/// <summary>
	/// Meal proposals and the weekly plan.
	/// </summary>
	Meals = 2,

	/// <summary>
	/// Logging what was eaten.
	/// </summary>
	FoodTracking = 3,

	/// <summary>
	/// Water tracking and reminders.
	/// </summary>
	Hydration = 4,

	/// <summary>
	/// Exercise plans and logs.
	/// </summary>
	Activity = 5,

	/// <summary>
	/// Health data, weight and energy targets.
	/// </summary>
	HealthProfile = 6,

	/// <summary>
	/// Following guidance from a dietitian or doctor.
	/// </summary>
	ProfessionalGuidance = 7,

	/// <summary>
	/// Supplement and medicine reminders.
	/// </summary>
	Supplements = 8,

	/// <summary>
	/// The stock of food at home.
	/// </summary>
	Pantry = 9,

	/// <summary>
	/// Shopping lists and trips.
	/// </summary>
	Shopping = 10,

	/// <summary>
	/// Importing from Health Connect.
	/// </summary>
	HealthConnect = 11,

	/// <summary>
	/// Reminders when near a shop.
	/// </summary>
	LocationReminders = 12,
}
