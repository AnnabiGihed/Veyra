namespace Veyra.Domain.Features.Health;

using System.Security.Cryptography;
using System.Text.Json;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds every number the health calculations use, so that one version and one hash can be reviewed and
///               approved. All values are drafts awaiting dietitian review.
/// </summary>
public sealed record HealthPolicy
{
	#region Static Instances
	/// <summary>
	/// Gets the draft policy of December 2026.
	/// </summary>
	public static HealthPolicy Draft { get; } = new();
	#endregion

	#region Properties
	/// <summary>
	/// Gets the version. Draft value awaiting dietitian review.
	/// </summary>
	public string Version { get; init; } = "draft-2026-12";

	/// <summary>
	/// Gets the energy factor of a sedentary week. Draft value awaiting dietitian review.
	/// </summary>
	public decimal SedentaryFactor { get; init; } = 1.2m;

	/// <summary>
	/// Gets the energy factor of light activity. Draft value awaiting dietitian review.
	/// </summary>
	public decimal LightFactor { get; init; } = 1.375m;

	/// <summary>
	/// Gets the energy factor of moderate activity. Draft value awaiting dietitian review.
	/// </summary>
	public decimal ModerateFactor { get; init; } = 1.55m;

	/// <summary>
	/// Gets the energy factor of high activity. Draft value awaiting dietitian review.
	/// </summary>
	public decimal HighFactor { get; init; } = 1.725m;

	/// <summary>
	/// Gets the weight term per kilogram of the Mifflin-St Jeor equation. Draft value awaiting dietitian review.
	/// </summary>
	public decimal FormulaPerKg { get; init; } = 10m;

	/// <summary>
	/// Gets the height term per centimetre of the equation. Draft value awaiting dietitian review.
	/// </summary>
	public decimal FormulaPerCm { get; init; } = 6.25m;

	/// <summary>
	/// Gets the age term per year of the equation. Draft value awaiting dietitian review.
	/// </summary>
	public decimal FormulaPerYear { get; init; } = 5m;

	/// <summary>
	/// Gets the constant of the male reference. Draft value awaiting dietitian review.
	/// </summary>
	public decimal MaleConstant { get; init; } = 5m;

	/// <summary>
	/// Gets the constant of the female reference. Draft value awaiting dietitian review.
	/// </summary>
	public decimal FemaleConstant { get; init; } = -161m;

	/// <summary>
	/// Gets the constant without a reference, the midpoint. Draft value awaiting dietitian review.
	/// </summary>
	public decimal UnspecifiedConstant { get; init; } = -78m;

	/// <summary>
	/// Gets the minimum intake of the female reference in kilocalories. Draft value awaiting dietitian review.
	/// </summary>
	public int FemaleMinimumKcal { get; init; } = 1200;

	/// <summary>
	/// Gets the minimum intake otherwise in kilocalories. Draft value awaiting dietitian review.
	/// </summary>
	public int DefaultMinimumKcal { get; init; } = 1500;

	/// <summary>
	/// Gets the highest intake guidance may name in kilocalories. Draft value awaiting dietitian review.
	/// </summary>
	public int MaximumKcal { get; init; } = 5000;

	/// <summary>
	/// Gets the largest daily deficit in kilocalories. Draft value awaiting dietitian review.
	/// </summary>
	public int MaximumDeficitKcal { get; init; } = 500;

	/// <summary>
	/// Gets the largest daily surplus in kilocalories. Draft value awaiting dietitian review.
	/// </summary>
	public int MaximumSurplusKcal { get; init; } = 300;

	/// <summary>
	/// Gets the energy of one kilogram of body weight change in kilocalories. Draft value awaiting dietitian review.
	/// </summary>
	public int KcalPerKg { get; init; } = 7700;

	/// <summary>
	/// Gets the protein per kilogram for a loss goal. Draft value awaiting dietitian review.
	/// </summary>
	public decimal LoseProteinPerKg { get; init; } = 1.2m;

	/// <summary>
	/// Gets the protein per kilogram to keep the weight. Draft value awaiting dietitian review.
	/// </summary>
	public decimal MaintainProteinPerKg { get; init; } = 1.0m;

	/// <summary>
	/// Gets the protein per kilogram for a gain goal. Draft value awaiting dietitian review.
	/// </summary>
	public decimal GainProteinPerKg { get; init; } = 1.4m;

	/// <summary>
	/// Gets the highest protein per kilogram guidance may ask for. Draft value awaiting dietitian review.
	/// </summary>
	public decimal MaximumProteinPerKg { get; init; } = 2.0m;

	/// <summary>
	/// Gets the lower body mass index for automatic targets and goal weights. Draft value awaiting dietitian review.
	/// </summary>
	public decimal MinimumBmi { get; init; } = 18.5m;

	/// <summary>
	/// Gets the upper body mass index for automatic targets. Draft value awaiting dietitian review.
	/// </summary>
	public decimal MaximumBmi { get; init; } = 39.9m;

	/// <summary>
	/// Gets the lowest body mass index at which a loss goal gets numbers. Draft value awaiting dietitian review.
	/// </summary>
	public decimal MinimumBmiForLoss { get; init; } = 21m;

	/// <summary>
	/// Gets the body mass index from which the class is overweight. Draft value awaiting dietitian review.
	/// </summary>
	public decimal OverweightBmi { get; init; } = 25m;

	/// <summary>
	/// Gets the body mass index from which the class is obese. Draft value awaiting dietitian review.
	/// </summary>
	public decimal ObeseBmi { get; init; } = 30m;

	/// <summary>
	/// Gets the youngest age for automatic targets. Draft value awaiting dietitian review.
	/// </summary>
	public int MinimumAge { get; init; } = 18;

	/// <summary>
	/// Gets the oldest age for automatic targets. Draft value awaiting dietitian review.
	/// </summary>
	public int MaximumAge { get; init; } = 75;

	/// <summary>
	/// Gets the water per kilogram in millilitres. Draft value awaiting dietitian review.
	/// </summary>
	public int WaterMlPerKg { get; init; } = 30;

	/// <summary>
	/// Gets the lowest calculated water target in millilitres. Draft value awaiting dietitian review.
	/// </summary>
	public int MinimumWaterMl { get; init; } = 1500;

	/// <summary>
	/// Gets the highest calculated water target in millilitres. Draft value awaiting dietitian review.
	/// </summary>
	public int MaximumWaterMl { get; init; } = 3500;

	/// <summary>
	/// Gets the extra water per half hour of exercise. Draft value awaiting dietitian review.
	/// </summary>
	public int ExerciseMlPerHalfHour { get; init; } = 350;

	/// <summary>
	/// Gets the most extra water exercise adds. Draft value awaiting dietitian review.
	/// </summary>
	public int MaximumExerciseMl { get; init; } = 1000;

	/// <summary>
	/// Gets the temperature in degrees Celsius from which a day is hot. Draft value awaiting dietitian review.
	/// </summary>
	public int HeatThresholdCelsius { get; init; } = 27;

	/// <summary>
	/// Gets the extra water of a hot day. Draft value awaiting dietitian review.
	/// </summary>
	public int HeatExtraMl { get; init; } = 500;

	/// <summary>
	/// Gets the lowest water target a person may set. Draft value awaiting dietitian review.
	/// </summary>
	public int MinimumOverrideMl { get; init; } = 1000;

	/// <summary>
	/// Gets the highest water target a person may set. Draft value awaiting dietitian review.
	/// </summary>
	public int MaximumOverrideMl { get; init; } = 4000;

	/// <summary>
	/// Gets the largest weekly weight change as a percentage of body weight. Draft value awaiting dietitian review.
	/// </summary>
	public decimal MaximumWeeklyChangePercent { get; init; } = 1m;

	/// <summary>
	/// Gets the weight of a new measurement in the smoothed trend. Draft value awaiting dietitian review.
	/// </summary>
	public decimal TrendAlpha { get; init; } = 0.25m;

	/// <summary>
	/// Gets the number of weighed days the trend needs before it leads to a suggestion. Draft value awaiting dietitian review.
	/// </summary>
	public int MinimumTrendWeights { get; init; } = 4;

	/// <summary>
	/// Gets the days the trend must cover before it leads to a suggestion. Draft value awaiting dietitian review.
	/// </summary>
	public int MinimumTrendDays { get; init; } = 14;

	/// <summary>
	/// Gets the deviation of the trend in kilograms per week that leads to a suggestion. Draft value awaiting dietitian review.
	/// </summary>
	public decimal TrendToleranceKgPerWeek { get; init; } = 0.25m;

	/// <summary>
	/// Gets the size of one adaptive step in kilocalories. Draft value awaiting dietitian review.
	/// </summary>
	public int AdaptiveStepKcal { get; init; } = 100;

	/// <summary>
	/// Gets the metabolic equivalent of walking. Draft value awaiting dietitian review.
	/// </summary>
	public decimal WalkMet { get; init; } = 3.5m;

	/// <summary>
	/// Gets the metabolic equivalent of running. Draft value awaiting dietitian review.
	/// </summary>
	public decimal RunMet { get; init; } = 8.3m;

	/// <summary>
	/// Gets the metabolic equivalent of cycling. Draft value awaiting dietitian review.
	/// </summary>
	public decimal CycleMet { get; init; } = 6.8m;

	/// <summary>
	/// Gets the metabolic equivalent of strength training. Draft value awaiting dietitian review.
	/// </summary>
	public decimal StrengthMet { get; init; } = 5m;

	/// <summary>
	/// Gets the metabolic equivalent of swimming. Draft value awaiting dietitian review.
	/// </summary>
	public decimal SwimMet { get; init; } = 6m;

	/// <summary>
	/// Gets the metabolic equivalent of yoga. Draft value awaiting dietitian review.
	/// </summary>
	public decimal YogaMet { get; init; } = 2.5m;

	/// <summary>
	/// Gets the metabolic equivalent of team sports. Draft value awaiting dietitian review.
	/// </summary>
	public decimal TeamSportMet { get; init; } = 7m;

	/// <summary>
	/// Gets the metabolic equivalent of other activity. Draft value awaiting dietitian review.
	/// </summary>
	public decimal OtherMet { get; init; } = 4m;
	#endregion

	#region Public Methods
	/// <summary>
	/// Calculates the hash that an approval names, over the version and every number.
	/// </summary>
	/// <returns>The SHA-256 of the canonical JSON in lower case hexadecimal.</returns>
	public string CalculateContentHash() => Convert.ToHexStringLower(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(this)));
	#endregion
}
