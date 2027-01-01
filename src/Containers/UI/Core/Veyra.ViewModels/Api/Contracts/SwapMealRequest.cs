namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Swaps the recipe of a meal.
/// </summary>
/// <param name="RecipeId">The recipe to cook.</param>
/// <param name="ExpectedRevision">The revision that was read.</param>
public sealed record SwapMealRequest(
	Guid RecipeId,
	int ExpectedRevision);
