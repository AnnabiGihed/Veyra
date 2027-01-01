namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : A subject a person may want to discuss with a professional.
/// </summary>
public enum CheckInTopic
{
	/// <summary>
	/// Foods a professional told the person to limit or avoid.
	/// </summary>
	DietaryRestrictions = 0,

	/// <summary>
	/// Whether a blood test is due.
	/// </summary>
	BloodTest = 1,

	/// <summary>
	/// Medicines that may matter for food or supplements.
	/// </summary>
	Medication = 2,

	/// <summary>
	/// Allergies or intolerances to confirm.
	/// </summary>
	Allergies = 3,

	/// <summary>
	/// A routine visit to a doctor.
	/// </summary>
	GeneralCheckUp = 4,
}
