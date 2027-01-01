namespace Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Everything one calculation of targets uses.
/// </summary>
/// <param name="Profile">The declared details.</param>
/// <param name="WeightKg">The latest weight.</param>
/// <param name="Goal">The weight goal, if any.</param>
/// <param name="Limits">The limits of applied professional guidance.</param>
/// <param name="Today">The current date of the person.</param>
/// <param name="RequestedKcal">An adaptive intake to use instead of the goal pace, still bounded.</param>
public sealed record TargetRequest(
	HealthProfileDetails Profile,
	decimal WeightKg,
	WeightGoalDetails? Goal,
	GuidanceLimits Limits,
	DateOnly Today,
	int? RequestedKcal = null);
