namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries one page of a list.
/// </summary>
/// <typeparam name="T">The type of the entries.</typeparam>
/// <param name="Items">The entries of the page.</param>
/// <param name="Page">The page number, starting at 1.</param>
/// <param name="PageSize">The requested size.</param>
/// <param name="Total">The entries over all pages.</param>
public sealed record PageResult<T>(
	IReadOnlyList<T> Items,
	int Page,
	int PageSize,
	int Total);
