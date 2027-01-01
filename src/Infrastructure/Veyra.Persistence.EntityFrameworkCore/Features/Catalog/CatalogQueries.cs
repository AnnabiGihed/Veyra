namespace Veyra.Persistence.EntityFrameworkCore.Features.Catalog;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Catalog;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Pages a filtered catalogue query.
/// </summary>
internal static class CatalogQueries
{
	#region Public Methods
	/// <summary>
	/// Reads one page of an ordered query.
	/// </summary>
	/// <typeparam name="T">The entry type.</typeparam>
	/// <param name="ordered">The filtered and ordered query.</param>
	/// <param name="search">The search.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The page.</returns>
	public static async Task<PageResult<T>> PageAsync<T>(this IQueryable<T> ordered, CatalogSearch search, CancellationToken cancellationToken)
		where T : class
	{
		var total = await ordered.CountAsync(cancellationToken).ConfigureAwait(false);
		var items = await ordered.Skip((search.Page - 1) * search.PageSize).Take(search.PageSize)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		return new PageResult<T>(items, search.Page, search.PageSize, total);
	}
	#endregion
}
