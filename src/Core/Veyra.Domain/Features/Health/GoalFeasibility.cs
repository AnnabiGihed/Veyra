namespace Veyra.Domain.Features.Health;

using System.Globalization;
using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Refuses a weight goal that the limits cannot meet and names the earliest possible date instead of adjusting
///               it silently.
/// </summary>
public static class GoalFeasibility
{
	#region Constants
	/// <summary>
	/// The days in a week.
	/// </summary>
	private const int DaysPerWeek = 7;
	#endregion

	#region Public Methods
	/// <summary>
	/// Checks a goal.
	/// </summary>
	/// <param name="goal">The goal.</param>
	/// <param name="heightCm">The height of the person.</param>
	/// <param name="policy">The policy.</param>
	/// <returns>Success, a validation failure, or a conflict when the goal is too low or too fast.</returns>
	public static Result Check(WeightGoalDetails goal, int heightCm, HealthPolicy policy)
	{
		ArgumentNullException.ThrowIfNull(goal);
		ArgumentNullException.ThrowIfNull(policy);
		var invalid = Invalid(goal);
		if (invalid is not null)
		{
			return Result.Failure(invalid);
		}

		if (IsTooLow(goal, heightCm, policy))
		{
			return Result.Failure(WeightGoalErrors.TooLow, ResultExceptionType.Conflict);
		}

		return EarliestDate(goal, policy) is { } earliest && goal.TargetDate < earliest
			? Result.Failure(TooFast(earliest), ResultExceptionType.Conflict)
			: Result.Success();
	}

	/// <summary>
	/// Checks whether the goal weight falls below the healthy lower boundary.
	/// </summary>
	/// <param name="goal">The goal.</param>
	/// <param name="heightCm">The height.</param>
	/// <param name="policy">The policy.</param>
	/// <returns>True when it does.</returns>
	public static bool IsTooLow(WeightGoalDetails goal, int heightCm, HealthPolicy policy) =>
		goal is { TargetWeightKg: { } target } && HealthMeasures.Bmi(target, heightCm) < policy.MinimumBmi;

	/// <summary>
	/// Calculates the first date at which the goal weight can be reached.
	/// </summary>
	/// <param name="goal">The goal.</param>
	/// <param name="policy">The policy.</param>
	/// <returns>The date, or null when the goal names no weight or keeps it.</returns>
	public static DateOnly? EarliestDate(WeightGoalDetails goal, HealthPolicy policy)
	{
		if (goal.Kind == WeightGoalKind.Maintain || goal.TargetWeightKg is not { } target)
		{
			return null;
		}

		var weeklyLimit = goal.StartWeightKg * policy.MaximumWeeklyChangePercent / 100m;
		var days = (int)Math.Ceiling(Math.Abs(goal.StartWeightKg - target) / weeklyLimit * DaysPerWeek);
		return goal.StartedOn.AddDays(days);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Finds a value that contradicts the goal.
	/// </summary>
	/// <param name="goal">The goal.</param>
	/// <returns>The error, or null.</returns>
	private static Error? Invalid(WeightGoalDetails goal)
	{
		if (goal.TargetDate <= goal.StartedOn)
		{
			return WeightGoalErrors.TargetDateInvalid;
		}

		if (goal.TargetWeightKg is not { } target)
		{
			return null;
		}

		if (target is < WeightEntry.MinimumKg or > WeightEntry.MaximumKg)
		{
			return WeightGoalErrors.TargetWeightInvalid;
		}

		var wrongWay = (goal.Kind == WeightGoalKind.Lose && target >= goal.StartWeightKg) || (goal.Kind == WeightGoalKind.Gain && target <= goal.StartWeightKg);
		return wrongWay ? WeightGoalErrors.DirectionInvalid : null;
	}

	/// <summary>
	/// Builds the failure that names the earliest date.
	/// </summary>
	/// <param name="earliest">The date.</param>
	/// <returns>The error.</returns>
	private static Error TooFast(DateOnly earliest) => new(
		"Health.Goal.TooFast",
		string.Create(CultureInfo.InvariantCulture, $"This pace is faster than allowed. The earliest date for this weight is {earliest:yyyy-MM-dd}."));
	#endregion
}
