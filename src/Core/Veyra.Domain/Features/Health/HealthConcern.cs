namespace Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Conditions a person declares that rule out automatic targets.
/// </summary>
[Flags]
public enum HealthConcern
{
	/// <summary>
	/// Nothing declared.
	/// </summary>
	None = 0,

	/// <summary>
	/// Pregnancy.
	/// </summary>
	Pregnancy = 1,

	/// <summary>
	/// Breastfeeding.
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
	/// A history of an eating disorder.
	/// </summary>
	EatingDisorderHistory = 32,

	/// <summary>
	/// Another condition that needs professional advice.
	/// </summary>
	OtherCondition = 64,
}
