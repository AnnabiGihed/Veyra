namespace Veyra.Application.Features.Pantry.ListItems;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks for one page of the pantry.
/// </summary>
/// <param name="Page">The page, from 1.</param>
/// <param name="PageSize">The number of items on a page.</param>
public sealed record ListPantryItemsQuery(int Page, int PageSize) : IQuery<PageResult<PantryItemView>>;
