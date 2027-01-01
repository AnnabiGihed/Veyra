namespace Veyra.Application.Features.Health.SaveWeightGoal;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Sets the weight goal, starting from the latest weight today.
/// </summary>
/// <param name="Kind">The direction.</param>
/// <param name="TargetWeightKg">The wanted weight.</param>
/// <param name="TargetDate">The wanted date.</param>
public sealed record SaveWeightGoalCommand(
	WeightGoalKind Kind,
	decimal? TargetWeightKg,
	DateOnly? TargetDate) : ICommand<WeightGoalView>;
