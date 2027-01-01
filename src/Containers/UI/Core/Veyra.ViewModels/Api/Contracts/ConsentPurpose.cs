namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the consent purpose of the API contract.
/// </summary>
public enum ConsentPurpose
{
	/// <summary>
	/// Storing and using health data, such as weight and sleep.
	/// </summary>
	HealthData = 0,

	/// <summary>
	/// Reading data from Health Connect on the phone.
	/// </summary>
	HealthConnectImport = 1,

	/// <summary>
	/// Using the phone's position for reminders near a shop.
	/// </summary>
	LocationReminders = 2,
}
