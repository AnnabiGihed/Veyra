namespace Veyra.Web.Features.Shared.Components;

using System.Globalization;
using Radzen;
using Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Loads a list page by page from the API, for the grids of the staff pages.
/// </summary>
/// <typeparam name="TItem">The type of a row.</typeparam>
public abstract class ListPageBase<TItem> : AdminPageBase
{
	#region Constants
	/// <summary>
	/// The rows of one grid page.
	/// </summary>
	protected const int PageSize = 20;
	#endregion

	#region Fields
	/// <summary>
	/// The page that the grid shows, starting at 1.
	/// </summary>
	private int page = 1;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the rows of the current page, or nothing before the grid asked for them. A grid asks only while it has no rows.
	/// </summary>
	protected IReadOnlyList<TItem>? Items { get; private set; }

	/// <summary>
	/// Gets the number that keys the grid; a new number gives a new grid, which starts at its first page.
	/// </summary>
	protected int ListVersion { get; private set; }

	/// <summary>
	/// Gets the rows over all pages.
	/// </summary>
	protected int Total { get; private set; }

	/// <summary>
	/// Gets a value indicating whether a page is being read.
	/// </summary>
	protected bool IsLoading { get; private set; } = true;

	/// <summary>
	/// Gets the path of the list below the API version, without paging.
	/// </summary>
	protected abstract string ListPath { get; }
	#endregion

	#region Protected Methods
	/// <summary>
	/// Reads the page that the grid asks for.
	/// </summary>
	/// <param name="args">The position of the grid.</param>
	/// <returns>A task that completes when the rows are shown.</returns>
	protected Task LoadAsync(LoadDataArgs args)
	{
		ArgumentNullException.ThrowIfNull(args);
		page = ((args.Skip ?? 0) / PageSize) + 1;
		return ReloadAsync();
	}

	/// <summary>
	/// Reads the current page again, for example after a change.
	/// </summary>
	/// <returns>A task that completes when the rows are shown.</returns>
	protected async Task ReloadAsync()
	{
		IsLoading = true;
		var separator = ListPath.Contains('?', StringComparison.Ordinal) ? '&' : '?';
		var path = string.Create(CultureInfo.InvariantCulture, $"{ListPath}{separator}page={page}&pageSize={PageSize}");
		var result = await Api.GetAsync<PageResult<TItem>>(path, PageCancellation);
		IsLoading = false;

		// A failure of an earlier change stays visible; only a failed read clears the rows.
		if (result is { IsSuccess: true, Value: { } loaded })
		{
			Items = loaded.Items;
			Total = loaded.Total;
		}
		else
		{
			Accept(result);
			Items = [];
			Total = 0;
		}

		StateHasChanged();
	}

	/// <summary>
	/// Starts again at the first page, after a filter changed or a form was left.
	/// </summary>
	protected void ResetList()
	{
		page = 1;
		Items = null;
		IsLoading = true;
		ListVersion++;
	}
	#endregion
}
