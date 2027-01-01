namespace Veyra.Application.Tests.Features.Health;

using Veyra.Application.Features.Health;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks that an adaptive step only starts from a target built from the current goal and profile.
/// </summary>
public sealed class HealthReaderTests
{
	#region Constants
	/// <summary>
	/// The intake of the confirmed target, inside the range the calculation allows.
	/// </summary>
	private const int ActiveKcal = 2600;
	#endregion

	#region Static Instances
	/// <summary>
	/// The date of the calculation.
	/// </summary>
	private static readonly DateOnly Today = new(2027, 3, 1);
	/// <summary>
	/// The date the active target was confirmed.
	/// </summary>
	private static readonly DateOnly Confirmed = new(2027, 2, 1);
	#endregion

	#region Adaptive Tests
	/// <summary>
	/// Verifies that a target of the current goal is adjusted by a step, and one of an earlier goal is calculated afresh.
	/// </summary>
	/// <param name="isSameGoal">Whether the target was built from the current goal.</param>
	/// <returns>A task that completes when the test finished.</returns>
	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public async Task Calculate_AdaptsOnlyFromCurrentGoal(bool isSameGoal)
	{
		var account = AccountId.New();
		var profile = HealthProfile.Create(account);
		profile.Update(new HealthProfileDetails(new DateOnly(1990, 1, 1), FormulaReference.Male, 180, ActivityLevel.Moderate, null, HealthConcern.None), Today);
		var goal = WeightGoal.Create(account);
		goal.Set(new WeightGoalDetails(WeightGoalKind.Maintain, null, null, 80m, Confirmed));
		var context = new TargetContext(profile, Weigh(account, 0, 80m), goal, GuidanceLimits.None, string.Empty);
		var inputs = context.Inputs with { GoalRevision = isSameGoal ? goal.Revision : Guid.NewGuid() };
		var reader = new HealthReader(new NoProfiles(), Rising(account), new OneTarget(Active(account, inputs)), new NoGuidance());

		var (candidate, isAdapted) = await reader.CalculateAsync(account, context, new ApplicablePolicy(HealthPolicy.Draft, false), Today, CancellationToken.None);

		Assert.Equal(isSameGoal, isAdapted);
		Assert.Equal(isSameGoal, candidate.Values?.Kcal == ActiveKcal - HealthPolicy.Draft.AdaptiveStepKcal);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Creates a typed weight.
	/// </summary>
	/// <param name="account">The account.</param>
	/// <param name="day">The days after the confirmation.</param>
	/// <param name="weightKg">The weight.</param>
	/// <returns>The entry.</returns>
	private static WeightEntry Weigh(AccountId account, int day, decimal weightKg) =>
		WeightEntry.Create(account, Confirmed.AddDays(day), weightKg, MeasurementSource.Manual, null, Today).Value;

	/// <summary>
	/// Creates a history that gains two kilograms per week.
	/// </summary>
	/// <param name="account">The account.</param>
	/// <returns>The store.</returns>
	private static FixedWeights Rising(AccountId account) =>
		new([Weigh(account, 0, 80m), Weigh(account, 7, 82m), Weigh(account, 14, 84m), Weigh(account, 21, 86m)]);

	/// <summary>
	/// Creates a confirmed target.
	/// </summary>
	/// <param name="account">The account.</param>
	/// <param name="inputs">The records it was built from.</param>
	/// <returns>The target.</returns>
	private static NutritionTarget Active(AccountId account, TargetInputs inputs)
	{
		var candidate = new TargetCandidate(TargetOutcome.Eligible, new TargetValues(ActiveKcal, 80, 2400), [], HealthPolicy.Draft.Version, false);
		var target = NutritionTarget.Propose(account, candidate, inputs, Confirmed, DateTimeOffset.UnixEpoch);
		target.Confirm(inputs, Confirmed, DateTimeOffset.UnixEpoch);
		return target;
	}
	#endregion
}
