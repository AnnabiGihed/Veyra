namespace Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Calculates the candidate targets. It is pure, so the same inputs always give the same answer.
/// </summary>
public static class NutritionTargetCalculator
{
	#region Constants
	/// <summary>
	/// The step intake is rounded to.
	/// </summary>
	private const int KcalStep = 10;
	#endregion

	#region Public Methods
	/// <summary>
	/// Calculates a candidate.
	/// </summary>
	/// <param name="request">The inputs.</param>
	/// <param name="policy">The policy.</param>
	/// <param name="isReviewed">Whether the policy was approved.</param>
	/// <returns>Numbers, or the reasons why there are none.</returns>
	public static TargetCandidate Calculate(TargetRequest request, HealthPolicy policy, bool isReviewed)
	{
		ArgumentNullException.ThrowIfNull(request);
		ArgumentNullException.ThrowIfNull(policy);
		var exclusions = TargetEligibility.Exclusions(request, policy);
		if (exclusions.Count > 0)
		{
			return new TargetCandidate(TargetOutcome.Ineligible, null, exclusions, policy.Version, isReviewed);
		}

		var obstacles = TargetEligibility.Obstacles(request, policy);
		if (obstacles.Count > 0)
		{
			return new TargetCandidate(TargetOutcome.Infeasible, null, obstacles, policy.Version, isReviewed);
		}

		List<TargetReason> reasons = [];
		var values = new TargetValues(Intake(request, policy, reasons), Protein(request, policy, reasons), Water(request, policy, reasons));
		return new TargetCandidate(TargetOutcome.Eligible, values, reasons.Distinct().ToList(), policy.Version, isReviewed);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Calculates the intake within the deficit, surplus, minimum and guidance limits.
	/// </summary>
	/// <param name="request">The inputs.</param>
	/// <param name="policy">The policy.</param>
	/// <param name="reasons">Collects what changed the value.</param>
	/// <returns>The intake in kilocalories.</returns>
	private static int Intake(TargetRequest request, HealthPolicy policy, List<TargetReason> reasons)
	{
		var need = EnergyNeed.Daily(request, policy);
		var wanted = request.RequestedKcal ?? (need + Pace(request, policy, reasons));
		var intake = Math.Clamp(wanted, need - policy.MaximumDeficitKcal, need + policy.MaximumSurplusKcal);
		var minimum = EnergyNeed.Minimum(request.Profile.FormulaReference, policy);
		if (intake < minimum)
		{
			intake = minimum;
			reasons.Add(TargetReason.MinimumIntakeApplied);
		}

		var rounded = (int)Math.Round(intake / KcalStep, MidpointRounding.AwayFromZero) * KcalStep;
		var limited = Math.Min(Math.Max(rounded, request.Limits.MinKcal ?? rounded), request.Limits.MaxKcal ?? int.MaxValue);
		if (limited != rounded)
		{
			reasons.Add(TargetReason.ProfessionalLimitApplied);
		}

		return limited;
	}

	/// <summary>
	/// Calculates the daily difference the goal asks for, within the limits.
	/// </summary>
	/// <param name="request">The inputs.</param>
	/// <param name="policy">The policy.</param>
	/// <param name="reasons">Collects what changed the value.</param>
	/// <returns>A negative value for loss, a positive one for gain.</returns>
	private static decimal Pace(TargetRequest request, HealthPolicy policy, List<TargetReason> reasons)
	{
		if (request.Goal is not { } goal || goal.Kind == WeightGoalKind.Maintain)
		{
			return 0;
		}

		var loses = goal.Kind == WeightGoalKind.Lose;
		var limit = loses ? policy.MaximumDeficitKcal : policy.MaximumSurplusKcal;
		var needed = (decimal)limit;
		if (goal.TargetWeightKg is { } target)
		{
			var remaining = loses ? request.WeightKg - target : target - request.WeightKg;
			var days = goal.TargetDate is { } date ? Math.Max(1, date.DayNumber - request.Today.DayNumber) : 0;
			needed = DailyNeed(remaining, days, limit, policy);
		}

		if (needed > limit)
		{
			reasons.Add(loses ? TargetReason.DeficitCapped : TargetReason.SurplusCapped);
			needed = limit;
		}

		return loses ? -needed : needed;
	}

	/// <summary>
	/// Spreads the remaining change over the remaining days.
	/// </summary>
	/// <param name="remainingKg">The change still to make.</param>
	/// <param name="days">The days until the target date; zero without one.</param>
	/// <param name="limit">The daily limit, used without a date.</param>
	/// <param name="policy">The policy.</param>
	/// <returns>The kilocalories per day; zero once the target weight is reached.</returns>
	private static decimal DailyNeed(decimal remainingKg, int days, int limit, HealthPolicy policy)
	{
		if (remainingKg <= 0)
		{
			return 0;
		}

		return days == 0 ? limit : remainingKg * policy.KcalPerKg / days;
	}

	/// <summary>
	/// Calculates the protein from the goal and guidance.
	/// </summary>
	/// <param name="request">The inputs.</param>
	/// <param name="policy">The policy.</param>
	/// <param name="reasons">Collects what changed the value.</param>
	/// <returns>The protein in grams.</returns>
	private static int Protein(TargetRequest request, HealthPolicy policy, List<TargetReason> reasons)
	{
		var perKg = request.Goal?.Kind switch
		{
			WeightGoalKind.Lose => policy.LoseProteinPerKg,
			WeightGoalKind.Gain => policy.GainProteinPerKg,
			_ => policy.MaintainProteinPerKg,
		};
		var grams = (int)Math.Round(perKg * request.WeightKg, MidpointRounding.AwayFromZero);
		if (request.Limits.MinProteinGrams > grams)
		{
			reasons.Add(TargetReason.ProfessionalLimitApplied);
			return request.Limits.MinProteinGrams.Value;
		}

		return grams;
	}

	/// <summary>
	/// Calculates the water from the weight and guidance.
	/// </summary>
	/// <param name="request">The inputs.</param>
	/// <param name="policy">The policy.</param>
	/// <param name="reasons">Collects what changed the value.</param>
	/// <returns>The water in millilitres.</returns>
	private static int Water(TargetRequest request, HealthPolicy policy, List<TargetReason> reasons)
	{
		var water = Math.Clamp((int)Math.Round(policy.WaterMlPerKg * request.WeightKg), policy.MinimumWaterMl, policy.MaximumWaterMl);
		if (request.Limits.MaxWaterMl < water)
		{
			reasons.Add(TargetReason.ProfessionalLimitApplied);
			return request.Limits.MaxWaterMl.Value;
		}

		return water;
	}
	#endregion
}
