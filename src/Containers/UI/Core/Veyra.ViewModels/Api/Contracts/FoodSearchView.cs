namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows what a search found; foods and recipes are paged side by side.
/// </summary>
/// <param name="Foods">The foods that match the term, one page of them.</param>
/// <param name="Recipes">The recipes that match the term.</param>
public sealed record FoodSearchView(
	PageResultOfFoodItemView Foods,
	PageResultOfRecipeSummaryView Recipes);
