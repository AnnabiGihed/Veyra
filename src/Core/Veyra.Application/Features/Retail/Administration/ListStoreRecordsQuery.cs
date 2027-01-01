namespace Veyra.Application.Features.Retail.Administration;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks staff's page of stores.
/// </summary>
/// <param name="Page">The page, from 1.</param>
/// <param name="PageSize">The number of items on a page.</param>
/// <param name="Search">Words of a name or address in any order, or nothing for every store.</param>
public sealed record ListStoreRecordsQuery(int Page, int PageSize, string? Search) : IQuery<PageResult<StoreView>>;
