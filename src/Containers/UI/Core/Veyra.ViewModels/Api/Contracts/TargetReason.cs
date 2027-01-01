namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Codes that explain why a target is as it is, or why there is none.
/// </summary>
public enum TargetReason
{
	/// <summary>
	/// Pregnant.
	/// </summary>
	Pregnancy = 0,

	/// <summary>
	/// Breastfeeding.
	/// </summary>
	Breastfeeding = 1,

	/// <summary>
	/// A kidney condition.
	/// </summary>
	KidneyCondition = 2,

	/// <summary>
	/// A heart condition.
	/// </summary>
	HeartCondition = 3,

	/// <summary>
	/// Diabetes.
	/// </summary>
	Diabetes = 4,

	/// <summary>
	/// A past or present eating disorder.
	/// </summary>
	EatingDisorderHistory = 5,

	/// <summary>
	/// Another condition that calls for professional advice.
	/// </summary>
	OtherCondition = 6,

	/// <summary>
	/// Too young or too old for the estimate.
	/// </summary>
	AgeOutsideRange = 7,

	/// <summary>
	/// A body mass index outside the range the estimate holds for.
	/// </summary>
	BmiOutsideRange = 8,

	/// <summary>
	/// Already too light to aim at losing weight.
	/// </summary>
	BmiTooLowForLoss = 9,

	/// <summary>
	/// The goal weight would be unhealthy.
	/// </summary>
	GoalWeightTooLow = 10,

	/// <summary>
	/// The goal asks for a faster change than is safe.
	/// </summary>
	GoalTooFast = 11,

	/// <summary>
	/// Raised to the lowest safe daily energy.
	/// </summary>
	MinimumIntakeApplied = 12,

	/// <summary>
	/// The energy reduction was limited.
	/// </summary>
	DeficitCapped = 13,

	/// <summary>
	/// The energy increase was limited.
	/// </summary>
	SurplusCapped = 14,

	/// <summary>
	/// A limit from professional guidance was used.
	/// </summary>
	ProfessionalLimitApplied = 15,

	/// <summary>
	/// Weight changes more than the target predicts.
	/// </summary>
	TrendAboveExpected = 16,

	/// <summary>
	/// Weight changes less than the target predicts.
	/// </summary>
	TrendBelowExpected = 17,

	/// <summary>
	/// The guidance asks for something outside safe limits.
	/// </summary>
	GuidanceOutsideBounds = 18,
}
