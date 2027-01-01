namespace Veyra.Web.Features.Catalog;

using Microsoft.AspNetCore.Components;
using Veyra.Web.Features.Shared.Api;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Adds ingredients beyond the first page to the choices of a form.
/// </summary>
public partial class IngredientSearch
{
	#region Parameters
	/// <summary>
	/// Gets or sets the choices that the search adds to.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public IngredientDirectory Directory { get; set; } = default!; // Required by every page that shows this component.

	/// <summary>
	/// Gets or sets the announcement that the choices changed.
	/// </summary>
	[Parameter]
	public EventCallback Found { get; set; }
	#endregion

	#region Fields
	/// <summary>
	/// The typed name.
	/// </summary>
	private string text = string.Empty;

	/// <summary>
	/// The failure of the last search, or nothing.
	/// </summary>
	private ApiError? error;
	#endregion

	#region Event Handlers
	/// <summary>
	/// Searches for the typed name.
	/// </summary>
	/// <returns>A task that completes when the choices are updated.</returns>
	private async Task SearchAsync()
	{
		error = await Directory.SearchAsync(text, CancellationToken.None);
		await Found.InvokeAsync();
	}
	#endregion
}
