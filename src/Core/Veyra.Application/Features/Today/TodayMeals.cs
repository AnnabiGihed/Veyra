namespace Veyra.Application.Features.Today;

using Veyra.Application.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows the meals on Today.
/// </summary>
/// <param name="Meals">The meals of the date.</param>
/// <param name="EmptyReason">Why there is nothing, or null.</param>
public sealed record TodayMeals(IReadOnlyList<MealSlotView> Meals, string? EmptyReason);
