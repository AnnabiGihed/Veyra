namespace Veyra.Domain.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the recipes that fit one meal, or the rule that left none.
/// </summary>
/// <param name="Meals">The candidates, best first.</param>
/// <param name="BlockedBy">The rule that left none, or null.</param>
internal sealed record CandidateMeals(IReadOnlyList<PlannedMeal> Meals, MealConstraint? BlockedBy);
