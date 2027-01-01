namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : A weight goal as the apps see it.
/// </summary>
/// <param name="Kind">The direction.</param>
/// <param name="TargetWeightKg">The wanted weight.</param>
/// <param name="TargetDate">The wanted date.</param>
/// <param name="StartWeightKg">The weight at the start.</param>
/// <param name="StartedOn">The day the goal was set.</param>
/// <param name="Version">The version to send back when saving.</param>
public sealed record WeightGoalView(
	WeightGoalKind Kind,
	decimal? TargetWeightKg,
	DateOnly? TargetDate,
	decimal StartWeightKg,
	DateOnly StartedOn,
	int Version);
