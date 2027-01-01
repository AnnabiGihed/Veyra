namespace Veyra.Application.Features.Health.ListWeights;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks for the weights of a period.
/// </summary>
/// <param name="From">The first date.</param>
/// <param name="To">The last date.</param>
public sealed record ListWeightsQuery(
	DateOnly From,
	DateOnly To) : IQuery<IReadOnlyList<WeightView>>;
