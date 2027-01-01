namespace Veyra.Domain.Features.Meals;

using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes one meal of a planned week.
/// </summary>
/// <param name="Date">The day.</param>
/// <param name="Kind">The meal.</param>
/// <param name="State">What happens.</param>
/// <param name="RecipeId">The recipe.</param>
/// <param name="RecipeVersion">The frozen version of the recipe.</param>
/// <param name="Servings">Portions eaten.</param>
/// <param name="CookedServings">Portions cooked at this meal or for it, leftovers included; zero for a leftover.</param>
/// <param name="IsLocked">Whether regeneration keeps it.</param>
/// <param name="LeftoverOf">The day the dish was planned as fresh, for a leftover of the same kind of meal.</param>
/// <param name="CookedOn">The day it is cooked.</param>
/// <param name="Reasons">Why it looks as it does.</param>
/// <param name="Substitutions">Ingredients replaced.</param>
/// <param name="OmittedIngredientIds">Optional ingredients left out.</param>
/// <param name="BlockedBy">What kept it from being filled.</param>
public sealed record PlannedMeal(
	DateOnly Date,
	MealKind Kind,
	SlotState State,
	Guid? RecipeId,
	int RecipeVersion,
	int Servings,
	int CookedServings,
	bool IsLocked,
	DateOnly? LeftoverOf,
	DateOnly? CookedOn,
	IReadOnlyList<SlotReason> Reasons,
	IReadOnlyList<IngredientSubstitution> Substitutions,
	IReadOnlyList<Guid> OmittedIngredientIds,
	MealConstraint? BlockedBy)
{
	#region Public Methods
	/// <summary>
	/// Lists the ingredient lines this meal really uses: omitted lines gone and substitutes applied.
	/// </summary>
	/// <param name="content">The recipe of the meal.</param>
	/// <returns>The lines.</returns>
	public IReadOnlyList<RecipeLine> LinesUsed(RecipeContent content)
	{
		ArgumentNullException.ThrowIfNull(content);
		return
		[
			.. content.Lines.Where(line => !OmittedIngredientIds.Contains(line.IngredientId))
				.Select(line => line with
				{
					IngredientId = Substitutions.FirstOrDefault(change => change.IngredientId == line.IngredientId)?.ReplacementId ?? line.IngredientId,
				}),
		];
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Creates a meal without a recipe.
	/// </summary>
	/// <param name="date">The day.</param>
	/// <param name="kind">The meal.</param>
	/// <param name="state">What happens instead.</param>
	/// <param name="blockedBy">What kept it from being filled.</param>
	/// <returns>A meal that holds no recipe.</returns>
	public static PlannedMeal Without(DateOnly date, MealKind kind, SlotState state, MealConstraint? blockedBy = null) =>
		new(date, kind, state, null, 0, 0, 0, false, null, null, [], [], [], blockedBy);
	#endregion
}
