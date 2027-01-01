namespace Veyra.Application.Features.Catalog;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes a search in the catalogue.
/// </summary>
/// <param name="Term">Words of the name, or null for everything.</param>
/// <param name="Status">The status staff filter on.</param>
/// <param name="Viewer">The person searching, who sees published shared entries and their own; null for staff, who see every shared entry.</param>
/// <param name="Page">The page, from 1.</param>
/// <param name="PageSize">The most entries.</param>
public sealed record CatalogSearch(string? Term, CatalogStatus? Status, AccountId? Viewer, int Page, int PageSize);
