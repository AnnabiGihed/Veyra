namespace Veyra.Web.Features.Catalog;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Edits a text in the three languages of the catalog.
/// </summary>
public partial class LocalizedTextFields
{
	#region Parameters
	/// <summary>
	/// Gets or sets the words of the labels.
	/// </summary>
	[Parameter]
	public string Label { get; set; } = "Name";

	/// <summary>
	/// Gets or sets the start of the input names.
	/// </summary>
	[Parameter]
	public string Prefix { get; set; } = "Name";

	/// <summary>
	/// Gets or sets the edited text.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public LocalizedTextForm Value { get; set; } = new();
	#endregion
}
