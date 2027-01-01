namespace Veyra.Application.Features.Retail.Administration;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks staff's page of import runs.
/// </summary>
/// <param name="Page">The page, from 1.</param>
/// <param name="PageSize">The number of items on a page.</param>
public sealed record ListImportRunsQuery(int Page, int PageSize) : IQuery<PageResult<ImportRunView>>;
