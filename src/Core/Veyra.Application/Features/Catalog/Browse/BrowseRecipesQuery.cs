namespace Veyra.Application.Features.Catalog.Browse;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Searches the recipes a person may use.
/// </summary>
/// <param name="Search">Words of the name.</param>
/// <param name="Page">The page, from 1.</param>
/// <param name="PageSize">The most entries.</param>
public sealed record BrowseRecipesQuery(string? Search, int Page, int PageSize) : IQuery<PageResult<RecipeSummaryView>>;
