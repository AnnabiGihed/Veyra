namespace Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Suggests a small change of intake when the weight trend leaves the goal pace. It only suggests.
/// </summary>
public static class AdaptiveTarget
{
	#region Constants

	/// <summary>
	/// The days in a week.
	/// </summary>
	private const decimal DaysPerWeek = 7m;
	#endregion

	#region Public Methods
	/// <summary>
	/// Calculates the adjusted intake.
	/// </summary>
	/// <param name="activeKcal">The confirmed intake.</param>
	/// <param name="goal">The goal.</param>
	/// <param name="trend">The trend points since the confirmed target.</param>
	/// <param name="policy">The policy.</param>
	/// <returns>The wanted intake and its reason, or null when the data is too little or the pace is fine.</returns>
	public static (int Kcal, TargetReason Reason)? Suggest(int activeKcal, WeightGoalDetails goal, IReadOnlyList<WeightTrendPoint> trend, HealthPolicy policy)
	{
		ArgumentNullException.ThrowIfNull(goal);
		ArgumentNullException.ThrowIfNull(trend);
		ArgumentNullException.ThrowIfNull(policy);
		if (trend.Count < policy.MinimumTrendWeights)
		{
			return null;
		}

		var days = trend[^1].Date.DayNumber - trend[0].Date.DayNumber;
		if (days < policy.MinimumTrendDays)
		{
			return null;
		}

		var actual = (trend[^1].TrendKg - trend[0].TrendKg) / days * DaysPerWeek;
		var deviation = actual - ExpectedPerWeek(goal, policy);
		if (Math.Abs(deviation) <= policy.TrendToleranceKgPerWeek)
		{
			return null;
		}

		return deviation > 0
			? (activeKcal - policy.AdaptiveStepKcal, TargetReason.TrendAboveExpected)
			: (activeKcal + policy.AdaptiveStepKcal, TargetReason.TrendBelowExpected);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Calculates the weekly change the goal expects.
	/// </summary>
	/// <param name="goal">The goal.</param>
	/// <param name="policy">The policy.</param>
	/// <returns>Kilograms per week; negative for loss.</returns>
	private static decimal ExpectedPerWeek(WeightGoalDetails goal, HealthPolicy policy)
	{
		if (goal.Kind == WeightGoalKind.Maintain)
		{
			return 0;
		}

		var loses = goal.Kind == WeightGoalKind.Lose;
		var fastest = (loses ? policy.MaximumDeficitKcal : policy.MaximumSurplusKcal) * DaysPerWeek / policy.KcalPerKg;
		var planned = goal is { TargetWeightKg: { } target, TargetDate: { } date }
			? Math.Min(fastest, Math.Abs(target - goal.StartWeightKg) * DaysPerWeek / Math.Max(1, date.DayNumber - goal.StartedOn.DayNumber))
			: fastest;
		return loses ? -planned : planned;
	}
	#endregion
}
