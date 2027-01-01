namespace Veyra.Domain.Tests.Features.Health;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks that limits applied earlier give no number once they no longer fit, and that check-in answers stay
///               few.
/// </summary>
public sealed class GuidanceFitTests
{
	#region Guidance Fit Tests
	/// <summary>
	/// Verifies that a maximum under the floor of the current reference gives no number.
	/// </summary>
	/// <param name="reference">The formula reference.</param>
	/// <param name="isEligible">Whether numbers are expected.</param>
	[Theory]
	[InlineData(FormulaReference.Female, true)]
	[InlineData(FormulaReference.Male, false)]
	[InlineData(FormulaReference.Unspecified, false)]
	public void Calculate_MaximumUnderFloor_IsIneligible(FormulaReference reference, bool isEligible)
	{
		var request = HealthExamples.Request() with { Profile = HealthExamples.Man() with { FormulaReference = reference }, Limits = new GuidanceLimits(null, 1300, null, null) };

		var candidate = NutritionTargetCalculator.Calculate(request, HealthPolicy.Draft, false);

		Assert.Equal(isEligible, candidate.Outcome == TargetOutcome.Eligible);
		Assert.Equal(!isEligible, candidate.Values is null);
		Assert.Equal(!isEligible, candidate.Reasons.Contains(TargetReason.GuidanceOutsideBounds));
	}

	/// <summary>
	/// Verifies that a protein minimum above the maximum per kilogram of a lower weight gives no number.
	/// </summary>
	/// <param name="weightKg">The weight.</param>
	/// <param name="isEligible">Whether numbers are expected.</param>
	[Theory]
	[InlineData(80, true)]
	[InlineData(70, false)]
	public void Calculate_ProteinAboveMaximum_IsIneligible(int weightKg, bool isEligible)
	{
		var request = HealthExamples.Request(weightKg) with { Limits = new GuidanceLimits(null, null, 150, null) };

		var candidate = NutritionTargetCalculator.Calculate(request, HealthPolicy.Draft, false);

		Assert.Equal(isEligible, candidate.Outcome == TargetOutcome.Eligible);
	}
	#endregion

	#region Check-In Tests
	/// <summary>
	/// Verifies that a later answer of the same day replaces the earlier one of that topic only.
	/// </summary>
	[Fact]
	public void Answer_SameTopicAndDay_Replaces()
	{
		var checkIn = HealthCheckIn.Create(AccountId.New());
		checkIn.Answer(CheckInTopic.BloodTest, CheckInOutcome.NotNow, null, [], HealthExamples.Today);
		checkIn.Answer(CheckInTopic.BloodTest, CheckInOutcome.Discussed, null, [], HealthExamples.Today);

		checkIn.Answer(CheckInTopic.BloodTest, CheckInOutcome.NotNow, null, [], HealthExamples.Today.AddDays(1));

		Assert.Equal([CheckInOutcome.Discussed, CheckInOutcome.NotNow], checkIn.Answers.Select(answer => answer.Outcome));
	}

	/// <summary>
	/// Verifies that answers older than twenty four months are dropped when a new one is written.
	/// </summary>
	[Fact]
	public void Answer_OldAnswers_AreDropped()
	{
		var checkIn = HealthCheckIn.Create(AccountId.New());
		checkIn.Answer(CheckInTopic.BloodTest, CheckInOutcome.Discussed, null, [], HealthExamples.Today.AddMonths(-25));
		checkIn.Answer(CheckInTopic.BloodTest, CheckInOutcome.Discussed, null, [], HealthExamples.Today.AddMonths(-24));

		checkIn.Answer(CheckInTopic.BloodTest, CheckInOutcome.NotNow, null, [], HealthExamples.Today);

		Assert.Equal([HealthExamples.Today.AddMonths(-24), HealthExamples.Today], checkIn.Answers.Select(answer => answer.AnsweredOn));
	}
	#endregion
}
