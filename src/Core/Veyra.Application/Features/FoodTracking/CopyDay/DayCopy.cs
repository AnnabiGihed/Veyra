namespace Veyra.Application.Features.FoodTracking.CopyDay;

using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names what to copy onto a day.
/// </summary>
/// <param name="Date">The day to copy onto.</param>
/// <param name="From">The day to copy, or null for the day before.</param>
/// <param name="Meal">Only this meal, or null for all.</param>
public sealed record DayCopy(DateOnly Date, DateOnly? From, MealKind? Meal);
