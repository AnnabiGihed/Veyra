namespace Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Decides whether a person gets automatic numbers at all.
/// </summary>
public static class TargetEligibility
{
	#region Static Instances
	/// <summary>
	/// The reason of each declared condition.
	/// </summary>
	private static readonly (HealthConcern Concern, TargetReason Reason)[] Concerns =
	[
		(HealthConcern.Pregnancy, TargetReason.Pregnancy),
		(HealthConcern.Breastfeeding, TargetReason.Breastfeeding),
		(HealthConcern.KidneyCondition, TargetReason.KidneyCondition),
		(HealthConcern.HeartCondition, TargetReason.HeartCondition),
		(HealthConcern.Diabetes, TargetReason.Diabetes),
		(HealthConcern.EatingDisorderHistory, TargetReason.EatingDisorderHistory),
		(HealthConcern.OtherCondition, TargetReason.OtherCondition),
	];
	#endregion

	#region Public Methods
	/// <summary>
	/// Lists why the person is not offered automatic targets.
	/// </summary>
	/// <param name="request">The inputs.</param>
	/// <param name="policy">The policy.</param>
	/// <returns>The reasons; empty when eligible.</returns>
	public static IReadOnlyList<TargetReason> Exclusions(TargetRequest request, HealthPolicy policy)
	{
		ArgumentNullException.ThrowIfNull(request);
		ArgumentNullException.ThrowIfNull(policy);
		var reasons = Concerns.Where(entry => request.Profile.Concerns.HasFlag(entry.Concern)).Select(entry => entry.Reason).ToList();
		var age = HealthMeasures.Age(request.Profile.BirthDate, request.Today);
		if (age < policy.MinimumAge || age > policy.MaximumAge)
		{
			reasons.Add(TargetReason.AgeOutsideRange);
		}

		var bmi = HealthMeasures.Bmi(request.WeightKg, request.Profile.HeightCm);
		if (bmi < policy.MinimumBmi || bmi > policy.MaximumBmi)
		{
			reasons.Add(TargetReason.BmiOutsideRange);
		}

		if (request.Goal?.Kind == WeightGoalKind.Lose && bmi < policy.MinimumBmiForLoss)
		{
			reasons.Add(TargetReason.BmiTooLowForLoss);
		}

		// Limits were inside the policy when applied; a later profile or weight can move them outside, and then no number is safe.
		if (GuidanceBounds.Check(request.Limits, request.Profile.FormulaReference, request.WeightKg, policy).IsFailure)
		{
			reasons.Add(TargetReason.GuidanceOutsideBounds);
		}

		return reasons;
	}

	/// <summary>
	/// Lists why the goal itself cannot be met.
	/// </summary>
	/// <param name="request">The inputs.</param>
	/// <param name="policy">The policy.</param>
	/// <returns>The reasons; empty when the goal is feasible.</returns>
	public static IReadOnlyList<TargetReason> Obstacles(TargetRequest request, HealthPolicy policy)
	{
		ArgumentNullException.ThrowIfNull(request);
		ArgumentNullException.ThrowIfNull(policy);
		List<TargetReason> reasons = [];
		if (request.Goal is not { } goal)
		{
			return reasons;
		}

		if (GoalFeasibility.IsTooLow(goal, request.Profile.HeightCm, policy))
		{
			reasons.Add(TargetReason.GoalWeightTooLow);
		}

		if (GoalFeasibility.EarliestDate(goal, policy) is { } earliest && goal.TargetDate < earliest)
		{
			reasons.Add(TargetReason.GoalTooFast);
		}

		return reasons;
	}
	#endregion
}
