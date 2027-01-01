namespace Veyra.Domain.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries what a new revision of a week is made of.
/// </summary>
/// <param name="Monday">The first day.</param>
/// <param name="Meals">The meals.</param>
/// <param name="InputMark">A mark of the preferences, target and guidance it was planned from.</param>
/// <param name="Seed">The planner seed.</param>
/// <param name="PolicyVersion">The health policy that allowed planning.</param>
/// <param name="IsReviewed">Whether that policy was reviewed.</param>
public sealed record MealPlanDraft(DateOnly Monday, IReadOnlyList<PlannedMeal> Meals, string InputMark, int Seed, string PolicyVersion, bool IsReviewed);
