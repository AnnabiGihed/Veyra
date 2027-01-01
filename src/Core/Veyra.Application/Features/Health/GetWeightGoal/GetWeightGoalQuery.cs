namespace Veyra.Application.Features.Health.GetWeightGoal;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks for the weight goal.
/// </summary>
public sealed record GetWeightGoalQuery : IQuery<WeightGoalView>;
