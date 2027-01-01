namespace Veyra.Web.Features.Shared.Components;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Places a label that is bound to its input, so that a click and a screen reader reach the input.
/// </summary>
public partial class Field
{
	#region Parameters
	/// <summary>
	/// Gets or sets the words of the label.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public string Label { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the identifier of the input.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public string For { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the input.
	/// </summary>
	[Parameter]
	public RenderFragment? ChildContent { get; set; }
	#endregion
}
