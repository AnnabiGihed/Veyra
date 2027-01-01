namespace Veyra.Application.Features.Catalog.Browse;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Searches published ingredients, for custom recipes and dislikes.
/// </summary>
/// <param name="Search">Words of the name.</param>
/// <param name="Page">The page, from 1.</param>
/// <param name="PageSize">The most entries.</param>
public sealed record SearchIngredientsQuery(string? Search, int Page, int PageSize) : IQuery<PageResult<IngredientSummaryView>>;
