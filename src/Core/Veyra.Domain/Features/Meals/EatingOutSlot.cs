namespace Veyra.Domain.Features.Meals;

using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names a weekly meal a person eats elsewhere.
/// </summary>
/// <param name="Day">The weekday.</param>
/// <param name="Kind">The meal.</param>
public sealed record EatingOutSlot(DayOfWeek Day, MealKind Kind);
