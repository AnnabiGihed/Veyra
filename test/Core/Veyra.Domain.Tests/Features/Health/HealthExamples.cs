namespace Veyra.Domain.Tests.Features.Health;

using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Builds the health inputs the tests share.
/// </summary>
internal static class HealthExamples
{
	#region Static Instances
	/// <summary>
	/// The current date of the examples, a Monday.
	/// </summary>
	public static readonly DateOnly Today = new(2027, 1, 4);
	#endregion

	#region Internal Methods
	/// <summary>
	/// Builds a man of 37 years, 180 cm, moderately active.
	/// </summary>
	/// <returns>The details.</returns>
	public static HealthProfileDetails Man() => new(new DateOnly(1990, 1, 1), FormulaReference.Male, 180, ActivityLevel.Moderate, null, HealthConcern.None);

	/// <summary>
	/// Builds a request for the man at a weight.
	/// </summary>
	/// <param name="weightKg">The weight.</param>
	/// <param name="goal">The goal, if any.</param>
	/// <returns>The request.</returns>
	public static TargetRequest Request(decimal weightKg = 80m, WeightGoalDetails? goal = null) => new(Man(), weightKg, goal, GuidanceLimits.None, Today);

	/// <summary>
	/// Builds a loss goal that starts today.
	/// </summary>
	/// <param name="targetKg">The target weight.</param>
	/// <param name="date">The target date.</param>
	/// <returns>The goal.</returns>
	public static WeightGoalDetails Loss(decimal? targetKg = null, DateOnly? date = null) => new(WeightGoalKind.Lose, targetKg, date, 80m, Today);
	#endregion
}
