namespace Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists the purposes a person consents to separately from switching a feature on. Values are stored, so new
///               ones are only appended.
/// </summary>
public enum ConsentPurpose
{
	/// <summary>
	/// Processing health-related records to provide the features the person switched on.
	/// </summary>
	HealthData = 0,

	/// <summary>
	/// Importing records from Health Connect.
	/// </summary>
	HealthConnectImport = 1,

	/// <summary>
	/// Using the location on the phone for store reminders.
	/// </summary>
	LocationReminders = 2,
}
