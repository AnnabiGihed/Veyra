namespace Veyra.Domain.Features.FoodTracking;

using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : States when and how much was eaten.
/// </summary>
/// <param name="Date">The local day.</param>
/// <param name="ConsumedAtUtc">The moment.</param>
/// <param name="Meal">The meal it belongs to.</param>
/// <param name="Quantity">The amount in the unit of the snapshot.</param>
public sealed record Consumption(DateOnly Date, DateTimeOffset ConsumedAtUtc, MealKind Meal, decimal Quantity);
