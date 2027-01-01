namespace Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Derives age and body mass index.
/// </summary>
public static class HealthMeasures
{
	#region Constants
	/// <summary>
	/// The centimetres in a metre.
	/// </summary>
	private const decimal CentimetresPerMetre = 100m;
	#endregion

	#region Public Methods
	/// <summary>
	/// Calculates the age in whole years.
	/// </summary>
	/// <param name="birthDate">The date of birth.</param>
	/// <param name="today">The current date.</param>
	/// <returns>The age.</returns>
	public static int Age(DateOnly birthDate, DateOnly today)
	{
		var years = today.Year - birthDate.Year;
		return birthDate.AddYears(years) > today ? years - 1 : years;
	}

	/// <summary>
	/// Calculates the body mass index with one decimal.
	/// </summary>
	/// <param name="weightKg">The weight.</param>
	/// <param name="heightCm">The height.</param>
	/// <returns>The index.</returns>
	public static decimal Bmi(decimal weightKg, int heightCm)
	{
		var metres = heightCm / CentimetresPerMetre;
		return decimal.Round(weightKg / (metres * metres), 1, MidpointRounding.AwayFromZero);
	}

	/// <summary>
	/// Names the class of an index; information only.
	/// </summary>
	/// <param name="bmi">The index.</param>
	/// <param name="policy">The policy with the boundaries.</param>
	/// <returns>The class.</returns>
	public static BmiClass ClassOf(decimal bmi, HealthPolicy policy)
	{
		ArgumentNullException.ThrowIfNull(policy);
		if (bmi < policy.MinimumBmi)
		{
			return BmiClass.Underweight;
		}

		if (bmi < policy.OverweightBmi)
		{
			return BmiClass.Normal;
		}

		return bmi < policy.ObeseBmi ? BmiClass.Overweight : BmiClass.Obese;
	}
	#endregion
}
