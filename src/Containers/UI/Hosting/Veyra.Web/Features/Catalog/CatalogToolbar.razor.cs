namespace Veyra.Web.Features.Catalog;

using Microsoft.AspNetCore.Components;
using Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Offers the search, the state filter and the creation of a catalog list.
/// </summary>
public partial class CatalogToolbar
{
	#region Parameters
	/// <summary>
	/// Gets or sets the searched text.
	/// </summary>
	[Parameter]
	public string Search { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the announcement of a new searched text.
	/// </summary>
	[Parameter]
	public EventCallback<string> SearchChanged { get; set; }

	/// <summary>
	/// Gets or sets the chosen state, or nothing for all.
	/// </summary>
	[Parameter]
	public CatalogStatus? Status { get; set; }

	/// <summary>
	/// Gets or sets the announcement of a new state.
	/// </summary>
	[Parameter]
	public EventCallback<CatalogStatus?> StatusChanged { get; set; }

	/// <summary>
	/// Gets or sets the request to apply the filters.
	/// </summary>
	[Parameter]
	public EventCallback Apply { get; set; }

	/// <summary>
	/// Gets or sets the request for a new record.
	/// </summary>
	[Parameter]
	public EventCallback New { get; set; }
	#endregion

	#region Event Handlers
	/// <summary>
	/// Applies the typed text.
	/// </summary>
	/// <returns>A task that completes when the list is read.</returns>
	private Task ApplyAsync() => Apply.InvokeAsync();

	/// <summary>
	/// Filters on the chosen state at once.
	/// </summary>
	/// <param name="args">The chosen entry.</param>
	/// <returns>A task that completes when the list is read.</returns>
	private async Task SelectStatusAsync(ChangeEventArgs args)
	{
		CatalogStatus? chosen = Enum.TryParse<CatalogStatus>(args.Value as string, out var value) ? value : null;
		await StatusChanged.InvokeAsync(chosen);
		await Apply.InvokeAsync();
	}
	#endregion
}
