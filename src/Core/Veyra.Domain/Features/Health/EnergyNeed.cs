namespace Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Estimates the daily energy need and the lowest intake of a person.
/// </summary>
public static class EnergyNeed
{
	#region Public Methods
	/// <summary>
	/// Estimates the daily need with the Mifflin-St Jeor equation and an activity factor.
	/// </summary>
	/// <param name="request">The inputs.</param>
	/// <param name="policy">The policy.</param>
	/// <returns>The need in kilocalories.</returns>
	public static decimal Daily(TargetRequest request, HealthPolicy policy)
	{
		ArgumentNullException.ThrowIfNull(request);
		ArgumentNullException.ThrowIfNull(policy);
		var profile = request.Profile;
		var resting = (policy.FormulaPerKg * request.WeightKg)
			+ (policy.FormulaPerCm * profile.HeightCm)
			- (policy.FormulaPerYear * HealthMeasures.Age(profile.BirthDate, request.Today))
			+ Constant(profile.FormulaReference, policy);
		return resting * Factor(profile.ActivityLevel, policy);
	}

	/// <summary>
	/// Gives the lowest intake of a reference.
	/// </summary>
	/// <param name="reference">The reference.</param>
	/// <param name="policy">The policy.</param>
	/// <returns>The minimum in kilocalories.</returns>
	public static int Minimum(FormulaReference reference, HealthPolicy policy)
	{
		ArgumentNullException.ThrowIfNull(policy);
		return reference == FormulaReference.Female ? policy.FemaleMinimumKcal : policy.DefaultMinimumKcal;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Selects the formula constant.
	/// </summary>
	/// <param name="reference">The reference.</param>
	/// <param name="policy">The policy.</param>
	/// <returns>The constant.</returns>
	private static decimal Constant(FormulaReference reference, HealthPolicy policy) => reference switch
	{
		FormulaReference.Female => policy.FemaleConstant,
		FormulaReference.Male => policy.MaleConstant,
		_ => policy.UnspecifiedConstant,
	};

	/// <summary>
	/// Selects the activity factor.
	/// </summary>
	/// <param name="level">The level.</param>
	/// <param name="policy">The policy.</param>
	/// <returns>The factor.</returns>
	private static decimal Factor(ActivityLevel level, HealthPolicy policy) => level switch
	{
		ActivityLevel.Light => policy.LightFactor,
		ActivityLevel.Moderate => policy.ModerateFactor,
		ActivityLevel.High => policy.HighFactor,
		_ => policy.SedentaryFactor,
	};
	#endregion
}
