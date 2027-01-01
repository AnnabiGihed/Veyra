namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Conditions a person declares that rule out automatic targets.
/// </summary>
public enum HealthConcern
{
	/// <summary>
	/// Nothing to take into account.
	/// </summary>
	None = 0,

	/// <summary>
	/// Pregnant; weight loss targets are not offered.
	/// </summary>
	Pregnancy = 1,

	/// <summary>
	/// Breastfeeding; energy needs are higher.
	/// </summary>
	Breastfeeding = 2,

	/// <summary>
	/// A kidney condition.
	/// </summary>
	KidneyCondition = 4,

	/// <summary>
	/// A heart condition.
	/// </summary>
	HeartCondition = 8,

	/// <summary>
	/// Diabetes.
	/// </summary>
	Diabetes = 16,

	/// <summary>
	/// A past or present eating disorder.
	/// </summary>
	EatingDisorderHistory = 32,

	/// <summary>
	/// Another condition that calls for professional advice.
	/// </summary>
	OtherCondition = 64,
}
