namespace Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes a weight goal and where it started.
/// </summary>
/// <param name="Kind">The direction.</param>
/// <param name="TargetWeightKg">The wanted weight, if given.</param>
/// <param name="TargetDate">The wanted date, if given.</param>
/// <param name="StartWeightKg">The weight when the goal was set.</param>
/// <param name="StartedOn">The date the goal was set.</param>
public sealed record WeightGoalDetails(WeightGoalKind Kind, decimal? TargetWeightKg, DateOnly? TargetDate, decimal StartWeightKg, DateOnly StartedOn);
