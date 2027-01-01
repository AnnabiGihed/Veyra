namespace Veyra.Application.Features.Health.GetWeightTrend;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks for the smoothed weight of a period.
/// </summary>
/// <param name="From">The first date.</param>
/// <param name="To">The last date.</param>
public sealed record GetWeightTrendQuery(
	DateOnly From,
	DateOnly To) : IQuery<IReadOnlyList<WeightTrendPoint>>;
