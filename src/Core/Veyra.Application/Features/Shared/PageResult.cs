namespace Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries one page of a long list.
/// </summary>
/// <typeparam name="T">The item type.</typeparam>
/// <param name="Items">The items of the page.</param>
/// <param name="Page">The page, from 1.</param>
/// <param name="PageSize">The most items of a page.</param>
/// <param name="Total">The items of every page.</param>
public sealed record PageResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int Total)
{
	#region Constants
	/// <summary>
	/// The most items one page may hold.
	/// </summary>
	public const int MaximumPageSize = 100;

	/// <summary>
	/// The page size when none is asked.
	/// </summary>
	public const int DefaultPageSize = 20;

	/// <summary>
	/// The last page that can be asked.
	/// </summary>
	public const int MaximumPage = 10000;
	#endregion

	#region Public Methods
	/// <summary>
	/// Keeps the page, turning every item into another type.
	/// </summary>
	/// <typeparam name="TResult">The new item type.</typeparam>
	/// <param name="map">Turns an item.</param>
	/// <returns>The page of the new items.</returns>
	public PageResult<TResult> Map<TResult>(Func<T, TResult> map) => new([.. Items.Select(map)], Page, PageSize, Total);
	#endregion
}
