namespace Veyra.Domain.Tests.Features.Health;

using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the calculation of targets, its limits and who gets no numbers.
/// </summary>
public sealed class NutritionTargetCalculatorTests
{
	#region Calculation Tests
	/// <summary>
	/// Verifies the formula, the activity factor, protein and water of a maintaining adult.
	/// </summary>
	[Fact]
	public void Calculate_Maintain_ReturnsNeed()
	{
		var candidate = Calculate(HealthExamples.Request());

		Assert.Equal(new TargetValues(2700, 80, 2400), candidate.Values);
		Assert.False(candidate.IsReviewed);
		Assert.Equal("draft-2026-12", candidate.PolicyVersion);
	}

	/// <summary>
	/// Verifies that a loss goal takes at most the largest deficit and raises protein.
	/// </summary>
	[Fact]
	public void Calculate_Loss_AppliesDeficit()
	{
		var candidate = Calculate(HealthExamples.Request(goal: HealthExamples.Loss()));

		Assert.Equal(new TargetValues(2200, 96, 2400), candidate.Values);
	}

	/// <summary>
	/// Verifies that the intake never falls below the minimum of the reference.
	/// </summary>
	[Fact]
	public void Calculate_SmallNeed_AppliesMinimum()
	{
		var profile = new HealthProfileDetails(new DateOnly(1957, 1, 1), FormulaReference.Female, 150, ActivityLevel.Sedentary, null, HealthConcern.None);

		var candidate = Calculate(HealthExamples.Request(50m) with { Profile = profile });

		Assert.Equal(1200, candidate.Values?.Kcal);
		Assert.Contains(TargetReason.MinimumIntakeApplied, candidate.Reasons);
	}

	/// <summary>
	/// Verifies that professional limits bound the values.
	/// </summary>
	[Fact]
	public void Calculate_GuidanceLimits_AreApplied()
	{
		var candidate = Calculate(HealthExamples.Request() with { Limits = new GuidanceLimits(null, 2000, 120, 2000) });

		Assert.Equal(new TargetValues(2000, 120, 2000), candidate.Values);
		Assert.Contains(TargetReason.ProfessionalLimitApplied, candidate.Reasons);
	}
	#endregion

	#region Eligibility Tests
	/// <summary>
	/// Verifies that every declared condition gives a reason and no number.
	/// </summary>
	/// <param name="concern">The condition.</param>
	/// <param name="reason">The expected reason.</param>
	[Theory]
	[InlineData(HealthConcern.Pregnancy, TargetReason.Pregnancy)]
	[InlineData(HealthConcern.Breastfeeding, TargetReason.Breastfeeding)]
	[InlineData(HealthConcern.KidneyCondition, TargetReason.KidneyCondition)]
	[InlineData(HealthConcern.HeartCondition, TargetReason.HeartCondition)]
	[InlineData(HealthConcern.Diabetes, TargetReason.Diabetes)]
	[InlineData(HealthConcern.EatingDisorderHistory, TargetReason.EatingDisorderHistory)]
	[InlineData(HealthConcern.OtherCondition, TargetReason.OtherCondition)]
	public void Calculate_Concern_IsIneligible(HealthConcern concern, TargetReason reason)
	{
		var candidate = Calculate(HealthExamples.Request() with { Profile = HealthExamples.Man() with { Concerns = concern } });

		Assert.Equal(TargetOutcome.Ineligible, candidate.Outcome);
		Assert.Null(candidate.Values);
		Assert.Equal([reason], candidate.Reasons);
	}

	/// <summary>
	/// Verifies the age boundaries.
	/// </summary>
	/// <param name="birthYear">The year of birth, on the first of January.</param>
	/// <param name="isEligible">Whether numbers are expected.</param>
	[Theory]
	[InlineData(2010, false)]
	[InlineData(2009, true)]
	[InlineData(1952, true)]
	[InlineData(1951, false)]
	public void Calculate_Age_IsBounded(int birthYear, bool isEligible)
	{
		var profile = HealthExamples.Man() with { BirthDate = new DateOnly(birthYear, 1, 1) };

		var candidate = Calculate(HealthExamples.Request() with { Profile = profile });

		Assert.Equal(isEligible, candidate.Values is not null);
	}

	/// <summary>
	/// Verifies the body mass index boundaries, also the higher one of a loss goal.
	/// </summary>
	/// <param name="weightKg">The weight at 180 cm.</param>
	/// <param name="loses">Whether the goal is loss.</param>
	/// <param name="reason">The expected reason.</param>
	[Theory]
	[InlineData(59, false, TargetReason.BmiOutsideRange)]
	[InlineData(130, false, TargetReason.BmiOutsideRange)]
	[InlineData(65, true, TargetReason.BmiTooLowForLoss)]
	public void Calculate_Bmi_IsBounded(int weightKg, bool loses, TargetReason reason)
	{
		var candidate = Calculate(HealthExamples.Request(weightKg, loses ? HealthExamples.Loss() : null));

		Assert.Equal(TargetOutcome.Ineligible, candidate.Outcome);
		Assert.Contains(reason, candidate.Reasons);
	}

	/// <summary>
	/// Verifies that a goal that is too fast gives no numbers.
	/// </summary>
	[Fact]
	public void Calculate_GoalTooFast_IsInfeasible()
	{
		var candidate = Calculate(HealthExamples.Request(goal: HealthExamples.Loss(70m, HealthExamples.Today.AddDays(28))));

		Assert.Equal(TargetOutcome.Infeasible, candidate.Outcome);
		Assert.Equal([TargetReason.GoalTooFast], candidate.Reasons);
	}
	#endregion

	#region Feasibility Tests
	/// <summary>
	/// Verifies that the refusal names the earliest date.
	/// </summary>
	[Fact]
	public void Check_TooFast_SuggestsEarliestDate()
	{
		var result = GoalFeasibility.Check(HealthExamples.Loss(70m, HealthExamples.Today.AddDays(28)), 180, HealthPolicy.Draft);

		Assert.Equal("Health.Goal.TooFast", result.Error.Code);
		Assert.Contains("2027-04-02", result.Error.Message, StringComparison.Ordinal);
	}

	/// <summary>
	/// Verifies that a goal at the earliest date is accepted.
	/// </summary>
	[Fact]
	public void Check_EarliestDate_IsAccepted() =>
		Assert.True(GoalFeasibility.Check(HealthExamples.Loss(70m, new DateOnly(2027, 4, 2)), 180, HealthPolicy.Draft).IsSuccess);

	/// <summary>
	/// Verifies that a goal weight below the healthy boundary is refused.
	/// </summary>
	[Fact]
	public void Check_TargetTooLow_IsRefused() =>
		Assert.Equal(WeightGoalErrors.TooLow, GoalFeasibility.Check(HealthExamples.Loss(55m), 180, HealthPolicy.Draft).Error);

	/// <summary>
	/// Verifies that a loss goal above the start weight is refused.
	/// </summary>
	[Fact]
	public void Check_WrongDirection_IsRefused() =>
		Assert.Equal(WeightGoalErrors.DirectionInvalid, GoalFeasibility.Check(HealthExamples.Loss(90m), 180, HealthPolicy.Draft).Error);
	#endregion

	#region Policy Tests
	/// <summary>
	/// Verifies that the hash follows the numbers.
	/// </summary>
	[Fact]
	public void CalculateContentHash_ChangedNumber_Differs()
	{
		Assert.Equal(HealthPolicy.Draft.CalculateContentHash(), (HealthPolicy.Draft with { }).CalculateContentHash());
		Assert.NotEqual(HealthPolicy.Draft.CalculateContentHash(), (HealthPolicy.Draft with { MaximumDeficitKcal = 600 }).CalculateContentHash(), StringComparer.Ordinal);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Calculates with the draft policy.
	/// </summary>
	/// <param name="request">The request.</param>
	/// <returns>The candidate.</returns>
	private static TargetCandidate Calculate(TargetRequest request) => NutritionTargetCalculator.Calculate(request, HealthPolicy.Draft, false);
	#endregion
}
