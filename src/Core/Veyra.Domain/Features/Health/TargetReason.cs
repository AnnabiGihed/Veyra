namespace Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Codes that explain why a target is as it is, or why there is none.
/// </summary>
public enum TargetReason
{
	/// <summary>
	/// Pregnancy was declared.
	/// </summary>
	Pregnancy = 0,

	/// <summary>
	/// Breastfeeding was declared.
	/// </summary>
	Breastfeeding = 1,

	/// <summary>
	/// A kidney condition was declared.
	/// </summary>
	KidneyCondition = 2,

	/// <summary>
	/// A heart condition was declared.
	/// </summary>
	HeartCondition = 3,

	/// <summary>
	/// Diabetes was declared.
	/// </summary>
	Diabetes = 4,

	/// <summary>
	/// An eating disorder history was declared.
	/// </summary>
	EatingDisorderHistory = 5,

	/// <summary>
	/// Another condition was declared.
	/// </summary>
	OtherCondition = 6,

	/// <summary>
	/// The age is outside the range for automatic targets.
	/// </summary>
	AgeOutsideRange = 7,

	/// <summary>
	/// The body mass index is outside the range for automatic targets.
	/// </summary>
	BmiOutsideRange = 8,

	/// <summary>
	/// The body mass index is too low for a loss goal.
	/// </summary>
	BmiTooLowForLoss = 9,

	/// <summary>
	/// The goal weight would be below the healthy lower boundary.
	/// </summary>
	GoalWeightTooLow = 10,

	/// <summary>
	/// The goal asks for a faster change than allowed.
	/// </summary>
	GoalTooFast = 11,

	/// <summary>
	/// The intake was raised to the minimum.
	/// </summary>
	MinimumIntakeApplied = 12,

	/// <summary>
	/// The daily deficit was limited.
	/// </summary>
	DeficitCapped = 13,

	/// <summary>
	/// The daily surplus was limited.
	/// </summary>
	SurplusCapped = 14,

	/// <summary>
	/// A limit from professional guidance changed a value.
	/// </summary>
	ProfessionalLimitApplied = 15,

	/// <summary>
	/// The weight trend runs above the goal pace.
	/// </summary>
	TrendAboveExpected = 16,

	/// <summary>
	/// The weight trend runs below the goal pace.
	/// </summary>
	TrendBelowExpected = 17,

	/// <summary>
	/// The applied professional limits do not fit the current profile under the policy.
	/// </summary>
	GuidanceOutsideBounds = 18,
}
