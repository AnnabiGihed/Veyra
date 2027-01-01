namespace Veyra.Application.Features.Meals.Unavailable;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows the unavailable ingredients and the weeks that changed because of them.
/// </summary>
/// <param name="Preferences">The preferences with the new list.</param>
/// <param name="RevisedPlans">The new revisions.</param>
public sealed record UnavailableIngredientsView(MealPreferencesView Preferences, IReadOnlyList<MealPlanView> RevisedPlans);
