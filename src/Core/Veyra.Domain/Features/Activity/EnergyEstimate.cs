namespace Veyra.Domain.Features.Activity;

using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Estimates the energy of an activity from its metabolic equivalent. The result is informative and never
///               raises the intake budget.
/// </summary>
public static class EnergyEstimate
{
	#region Constants
	/// <summary>
	/// The minutes in an hour.
	/// </summary>
	private const decimal MinutesPerHour = 60m;
	#endregion

	#region Public Methods
	/// <summary>
	/// Estimates the energy.
	/// </summary>
	/// <param name="kind">The kind of activity.</param>
	/// <param name="minutes">The duration.</param>
	/// <param name="weightKg">The body weight.</param>
	/// <param name="policy">The policy.</param>
	/// <returns>The energy in kilocalories.</returns>
	public static int Kcal(ActivityKind kind, int minutes, decimal weightKg, HealthPolicy policy)
	{
		ArgumentNullException.ThrowIfNull(policy);
		var met = kind switch
		{
			ActivityKind.Walk => policy.WalkMet,
			ActivityKind.Run => policy.RunMet,
			ActivityKind.Cycle => policy.CycleMet,
			ActivityKind.Strength => policy.StrengthMet,
			ActivityKind.Swim => policy.SwimMet,
			ActivityKind.Yoga => policy.YogaMet,
			ActivityKind.TeamSport => policy.TeamSportMet,
			_ => policy.OtherMet,
		};
		return (int)Math.Round(met * weightKg * minutes / MinutesPerHour, MidpointRounding.AwayFromZero);
	}
	#endregion
}
