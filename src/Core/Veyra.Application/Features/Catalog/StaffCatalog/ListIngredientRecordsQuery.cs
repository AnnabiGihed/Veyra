namespace Veyra.Application.Features.Catalog.StaffCatalog;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists shared ingredients for staff.
/// </summary>
/// <param name="Search">Words of the name.</param>
/// <param name="Status">The status.</param>
/// <param name="Page">The page, from 1.</param>
/// <param name="PageSize">The most entries.</param>
public sealed record ListIngredientRecordsQuery(string? Search, CatalogStatus? Status, int Page, int PageSize) : IQuery<PageResult<IngredientRecordView>>;
