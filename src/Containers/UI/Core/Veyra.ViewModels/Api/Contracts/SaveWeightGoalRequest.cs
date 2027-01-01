namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a weight goal.
/// </summary>
/// <param name="Kind">The direction.</param>
/// <param name="TargetWeightKg">The wanted weight.</param>
/// <param name="TargetDate">The wanted date.</param>
public sealed record SaveWeightGoalRequest(
	WeightGoalKind Kind,
	decimal? TargetWeightKg,
	DateOnly? TargetDate);
