namespace Veyra.Domain.Tests.Features.Health;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the weight trend, the adaptive suggestion, confirmation and professional guidance.
/// </summary>
public sealed class TrendAndTargetTests
{
	#region Trend Tests
	/// <summary>
	/// Verifies the smoothing and the preference for a typed value.
	/// </summary>
	[Fact]
	public void Calculate_Entries_AreSmoothed()
	{
		var account = AccountId.New();
		var entries = new[]
		{
			Entry(account, 0, 80m),
			Entry(account, 1, 84m),
			WeightEntry.Create(account, HealthExamples.Today.AddDays(1), 90m, MeasurementSource.HealthConnect, "a", HealthExamples.Today.AddDays(30)).Value,
		};

		var trend = WeightTrend.Calculate(entries, HealthPolicy.Draft);

		Assert.Equal([80m, 81m], trend.Select(point => point.TrendKg));
	}

	/// <summary>
	/// Verifies that a flat trend against a loss goal suggests a smaller intake.
	/// </summary>
	[Fact]
	public void Suggest_FlatTrendOfLoss_LowersIntake()
	{
		var step = AdaptiveTarget.Suggest(2200, HealthExamples.Loss(), Flat(4, 7), HealthPolicy.Draft);

		Assert.Equal((2100, TargetReason.TrendAboveExpected), step);
	}

	/// <summary>
	/// Verifies that too little data suggests nothing.
	/// </summary>
	/// <param name="count">The number of weights.</param>
	/// <param name="spacing">The days between them.</param>
	[Theory]
	[InlineData(3, 7)]
	[InlineData(4, 3)]
	public void Suggest_LittleData_ReturnsNothing(int count, int spacing) =>
		Assert.Null(AdaptiveTarget.Suggest(2200, HealthExamples.Loss(), Flat(count, spacing), HealthPolicy.Draft));
	#endregion

	#region Confirmation Tests
	/// <summary>
	/// Verifies that changed inputs refuse the confirmation and unchanged ones activate once.
	/// </summary>
	[Fact]
	public void Confirm_Inputs_AreChecked()
	{
		var inputs = new TargetInputs(1, Guid.NewGuid(), null, string.Empty);
		var candidate = NutritionTargetCalculator.Calculate(HealthExamples.Request(), HealthPolicy.Draft, false);
		var target = NutritionTarget.Propose(AccountId.New(), candidate, inputs, HealthExamples.Today, DateTimeOffset.UnixEpoch);

		var stale = target.Confirm(inputs with { ProfileVersion = 2 }, HealthExamples.Today, DateTimeOffset.UnixEpoch);
		var confirmed = target.Confirm(inputs, HealthExamples.Today, DateTimeOffset.UnixEpoch);
		var again = target.Confirm(inputs, HealthExamples.Today, DateTimeOffset.UnixEpoch);

		Assert.Equal(NutritionTargetErrors.InputsChanged, stale.Error);
		Assert.True(confirmed.IsSuccess);
		Assert.Equal(TargetStatus.Active, target.Status);
		Assert.Equal(NutritionTargetErrors.NotProposed, again.Error);
	}
	#endregion

	#region Guidance Tests
	/// <summary>
	/// Verifies the bounds of professional limits.
	/// </summary>
	/// <param name="minKcal">The lowest intake.</param>
	/// <param name="maxWaterMl">The most water.</param>
	/// <param name="isInside">Whether the limits are allowed.</param>
	[Theory]
	[InlineData(1500, 4000, true)]
	[InlineData(1490, 4000, false)]
	[InlineData(1500, 4010, false)]
	public void Check_Limits_AreBounded(int minKcal, int maxWaterMl, bool isInside) =>
		Assert.Equal(isInside, GuidanceBounds.Check(new GuidanceLimits(minKcal, null, null, maxWaterMl), FormulaReference.Male, 80m, HealthPolicy.Draft).IsSuccess);

	/// <summary>
	/// Verifies that a revision stays out of force until applied and that ended guidance is closed.
	/// </summary>
	[Fact]
	public void Revise_Applied_KeepsVersions()
	{
		var content = new GuidanceContent(GuidanceKind.Dietitian, null, HealthExamples.Today, new GuidanceLimits(1800, null, null, null), [], null);
		var guidance = ProfessionalGuidance.Create(AccountId.New(), content, HealthExamples.Today, DateTimeOffset.UnixEpoch).Value;
		guidance.Apply();

		guidance.Revise(content with { Limits = new GuidanceLimits(1900, null, null, null) }, HealthExamples.Today, DateTimeOffset.UnixEpoch);

		Assert.Equal(1800, guidance.InForce?.MinKcal);
		Assert.Equal(2, guidance.Revisions.Count);
		guidance.End(DateTimeOffset.UnixEpoch);
		Assert.Null(guidance.InForce);
		Assert.Equal(GuidanceErrors.Ended, guidance.Apply().Error);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Creates a typed weight.
	/// </summary>
	/// <param name="account">The owner.</param>
	/// <param name="day">The days after today.</param>
	/// <param name="weightKg">The weight.</param>
	/// <returns>The entry.</returns>
	private static WeightEntry Entry(AccountId account, int day, decimal weightKg) =>
		WeightEntry.Create(account, HealthExamples.Today.AddDays(day), weightKg, MeasurementSource.Manual, null, HealthExamples.Today.AddDays(30)).Value;

	/// <summary>
	/// Creates a flat trend.
	/// </summary>
	/// <param name="count">The number of points.</param>
	/// <param name="spacing">The days between them.</param>
	/// <returns>The points.</returns>
	private static List<WeightTrendPoint> Flat(int count, int spacing) =>
		Enumerable.Range(0, count).Select(index => new WeightTrendPoint(HealthExamples.Today.AddDays(index * spacing), 80m, 80m)).ToList();
	#endregion
}
