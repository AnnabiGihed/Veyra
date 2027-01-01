namespace Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : A subject a person may want to discuss with a professional.
/// </summary>
public enum CheckInTopic
{
	/// <summary>
	/// Dietary restrictions.
	/// </summary>
	DietaryRestrictions = 0,

	/// <summary>
	/// A blood test.
	/// </summary>
	BloodTest = 1,

	/// <summary>
	/// Medication.
	/// </summary>
	Medication = 2,

	/// <summary>
	/// Allergies.
	/// </summary>
	Allergies = 3,

	/// <summary>
	/// A general check-up.
	/// </summary>
	GeneralCheckUp = 4,
}
