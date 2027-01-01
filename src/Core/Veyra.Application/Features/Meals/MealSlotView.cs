namespace Veyra.Application.Features.Meals;

using Veyra.Application.Features.Catalog.Browse;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows one meal of a week.
/// </summary>
/// <param name="StableId">The identifier of this day and meal across revisions.</param>
/// <param name="Date">The day.</param>
/// <param name="Kind">The meal.</param>
/// <param name="State">What happens.</param>
/// <param name="RecipeId">The recipe.</param>
/// <param name="RecipeVersion">The version of the recipe.</param>
/// <param name="RecipeName">The name of the recipe.</param>
/// <param name="Servings">Portions eaten.</param>
/// <param name="CookedServings">Portions cooked at this meal.</param>
/// <param name="IsLocked">Whether regeneration keeps it.</param>
/// <param name="LeftoverOfStableId">The meal whose cooking it finishes.</param>
/// <param name="CookedOn">When it is cooked.</param>
/// <param name="Reasons">Why it looks as it does.</param>
/// <param name="Substitutions">Ingredients replaced.</param>
/// <param name="Omitted">Optional ingredients left out.</param>
/// <param name="BlockedBy">What kept it from being filled.</param>
/// <param name="Suggestion">What to change so that it can be filled.</param>
/// <param name="NeedsReplacement">Whether a dish still to be cooked can no longer be.</param>
/// <param name="ReplacementReason">Why it cannot: withdrawn, or the rule it now breaks.</param>
public sealed record MealSlotView(
	Guid StableId,
	DateOnly Date,
	MealKind Kind,
	SlotState State,
	Guid? RecipeId,
	int RecipeVersion,
	string? RecipeName,
	int Servings,
	int CookedServings,
	bool IsLocked,
	Guid? LeftoverOfStableId,
	DateOnly? CookedOn,
	IReadOnlyList<SlotReason> Reasons,
	IReadOnlyList<SubstitutionView> Substitutions,
	IReadOnlyList<IngredientNameView> Omitted,
	MealConstraint? BlockedBy,
	string? Suggestion,
	bool NeedsReplacement,
	MealConstraint? ReplacementReason);
