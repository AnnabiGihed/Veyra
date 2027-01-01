namespace Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : One day of the smoothed weight.
/// </summary>
/// <param name="Date">The date.</param>
/// <param name="WeightKg">The measured weight.</param>
/// <param name="TrendKg">The smoothed weight.</param>
public sealed record WeightTrendPoint(DateOnly Date, decimal WeightKg, decimal TrendKg);
