namespace Veyra.Web.Features.Shared.Components;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Opens a page with its name, what it is for and its main actions, so that every page starts alike.
/// </summary>
public sealed partial class PageHeader
{
	#region Parameters
	/// <summary>
	/// Gets or sets the name of the page, also shown on the tab of the browser.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public string Title { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets one sentence on what staff do here, or nothing.
	/// </summary>
	[Parameter]
	public string? Description { get; set; }

	/// <summary>
	/// Gets or sets the buttons that act on the whole page, or nothing.
	/// </summary>
	[Parameter]
	public RenderFragment? ChildContent { get; set; }
	#endregion
}
