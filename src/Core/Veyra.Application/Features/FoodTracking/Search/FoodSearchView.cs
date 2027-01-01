namespace Veyra.Application.Features.FoodTracking.Search;

using Veyra.Application.Features.Catalog.Browse;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows what a search found; foods and recipes are paged side by side.
/// </summary>
/// <param name="Foods">The foods.</param>
/// <param name="Recipes">The recipes.</param>
public sealed record FoodSearchView(PageResult<FoodItemView> Foods, PageResult<RecipeSummaryView> Recipes);
