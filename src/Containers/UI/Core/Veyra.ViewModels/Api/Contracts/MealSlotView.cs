namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows one meal of a week.
/// </summary>
/// <param name="StableId">The identifier of this day and meal across revisions.</param>
/// <param name="Date">The day.</param>
/// <param name="Kind">The meal.</param>
/// <param name="State">What happens.</param>
/// <param name="RecipeId">The planned recipe, or <see langword="null"/> when no meal is cooked.</param>
/// <param name="RecipeVersion">The recipe version the plan was made with, so later edits do not change it.</param>
/// <param name="RecipeName">The recipe in the person's language, or <see langword="null"/>.</param>
/// <param name="Servings">Portions eaten.</param>
/// <param name="CookedServings">Portions cooked at this meal.</param>
/// <param name="IsLocked">Whether regeneration keeps it.</param>
/// <param name="LeftoverOfStableId">The meal whose cooking it finishes.</param>
/// <param name="CookedOn">The day the food is cooked, or <see langword="null"/>.</param>
/// <param name="Reasons">Why it looks as it does.</param>
/// <param name="Substitutions">Ingredients replaced.</param>
/// <param name="Omitted">Optional ingredients left out.</param>
/// <param name="BlockedBy">The limit that left the slot without a recipe, or <see langword="null"/>.</param>
/// <param name="Suggestion">What to change so that it can be filled.</param>
/// <param name="NeedsReplacement">Whether a dish still to be cooked can no longer be.</param>
/// <param name="ReplacementReason">The limit the planned recipe no longer meets, or <see langword="null"/>.</param>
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
