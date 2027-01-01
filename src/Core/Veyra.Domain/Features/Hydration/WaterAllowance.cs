namespace Veyra.Domain.Features.Hydration;

using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Adds the extra water of exercise and heat to a confirmed target.
/// </summary>
public static class WaterAllowance
{
	#region Constants
	/// <summary>
	/// The minutes of one exercise step.
	/// </summary>
	private const int ExerciseStepMinutes = 30;
	#endregion

	#region Public Methods
	/// <summary>
	/// Adjusts a confirmed target for one day.
	/// </summary>
	/// <param name="confirmedMl">The confirmed target.</param>
	/// <param name="exerciseMinutes">The exercise logged that day.</param>
	/// <param name="isHot">Whether the day is hot.</param>
	/// <param name="maximumMl">The most professional guidance allows, if named.</param>
	/// <param name="policy">The policy.</param>
	/// <returns>The target of the day in millilitres.</returns>
	public static int Adjust(int confirmedMl, int exerciseMinutes, bool isHot, int? maximumMl, HealthPolicy policy)
	{
		ArgumentNullException.ThrowIfNull(policy);
		var exercise = Math.Min(exerciseMinutes / ExerciseStepMinutes * policy.ExerciseMlPerHalfHour, policy.MaximumExerciseMl);
		var total = confirmedMl + exercise + (isHot ? policy.HeatExtraMl : 0);
		return Math.Min(total, maximumMl ?? total);
	}
	#endregion
}
