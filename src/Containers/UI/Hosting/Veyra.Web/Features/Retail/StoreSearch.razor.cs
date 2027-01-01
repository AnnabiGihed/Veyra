namespace Veyra.Web.Features.Retail;

using Microsoft.AspNetCore.Components;
using Veyra.Web.Features.Shared.Api;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Adds stores beyond the first page to the choices of a price.
/// </summary>
public partial class StoreSearch
{
	#region Parameters
	/// <summary>
	/// Gets or sets the choices that the search adds to.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public StoreDirectory Directory { get; set; } = default!; // Required by every page that shows this component.

	/// <summary>
	/// Gets or sets the announcement that the choices changed.
	/// </summary>
	[Parameter]
	public EventCallback Found { get; set; }
	#endregion

	#region Fields
	/// <summary>
	/// The typed text.
	/// </summary>
	private string text = string.Empty;

	/// <summary>
	/// The failure of the last search, or nothing.
	/// </summary>
	private ApiError? error;
	#endregion

	#region Event Handlers
	/// <summary>
	/// Searches for the typed text.
	/// </summary>
	/// <returns>A task that completes when the choices are updated.</returns>
	private async Task SearchAsync()
	{
		error = await Directory.SearchAsync(text, CancellationToken.None);
		await Found.InvokeAsync();
	}
	#endregion
}
