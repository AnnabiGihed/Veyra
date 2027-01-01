namespace Veyra.Domain.Features.Health;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Keeps professional limits inside the same safety boundary as the calculation.
/// </summary>
public static class GuidanceBounds
{
	#region Public Methods
	/// <summary>
	/// Checks limits.
	/// </summary>
	/// <param name="limits">The combined limits that would be in force.</param>
	/// <param name="reference">The formula reference of the person.</param>
	/// <param name="weightKg">The latest weight.</param>
	/// <param name="policy">The policy.</param>
	/// <returns>Success, or a conflict with <see cref="GuidanceErrors.OutsideBounds"/>.</returns>
	public static Result Check(GuidanceLimits limits, FormulaReference reference, decimal weightKg, HealthPolicy policy)
	{
		ArgumentNullException.ThrowIfNull(limits);
		ArgumentNullException.ThrowIfNull(policy);
		var floor = EnergyNeed.Minimum(reference, policy);
		var inside = IsWithin(limits.MinKcal, floor, policy.MaximumKcal)
			&& IsWithin(limits.MaxKcal, floor, policy.MaximumKcal)
			&& !(limits.MinKcal > limits.MaxKcal)
			&& IsWithin(limits.MinProteinGrams, 0, (int)(policy.MaximumProteinPerKg * weightKg))
			&& IsWithin(limits.MaxWaterMl, policy.MinimumOverrideMl, policy.MaximumOverrideMl);
		return inside ? Result.Success() : Result.Failure(GuidanceErrors.OutsideBounds, ResultExceptionType.Conflict);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks an optional value against a range.
	/// </summary>
	/// <param name="value">The value.</param>
	/// <param name="lowest">The lowest allowed.</param>
	/// <param name="highest">The highest allowed.</param>
	/// <returns>True when the value is absent or inside.</returns>
	private static bool IsWithin(int? value, int lowest, int highest) => value is not { } number || (number >= lowest && number <= highest);
	#endregion
}
