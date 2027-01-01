namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries one page of a long list.
/// </summary>
/// <param name="Items">The items of the page.</param>
/// <param name="Page">The page, from 1.</param>
/// <param name="PageSize">The most items of a page.</param>
/// <param name="Total">The items of every page.</param>
public sealed record PageResultOfIngredientSummaryView(
	IReadOnlyList<IngredientSummaryView> Items,
	int Page,
	int PageSize,
	int Total);
