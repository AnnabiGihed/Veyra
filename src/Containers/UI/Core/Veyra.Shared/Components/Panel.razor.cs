namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Is the card that holds one subject of a screen under its heading, with an optional link to more.
/// </summary>
public sealed partial class Panel
{
	#region Parameters
	/// <summary>
	/// Gets or sets the heading.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public string Title { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the name of the symbol beside the heading, or <see langword="null"/> for none.
	/// </summary>
	[Parameter]
	public string? Icon { get; set; }

	/// <summary>
	/// Gets or sets the colour family.
	/// </summary>
	[Parameter]
	public Tone Tone { get; set; }

	/// <summary>
	/// Gets or sets further classes of the card.
	/// </summary>
	[Parameter]
	public string? Class { get; set; }

	/// <summary>
	/// Gets or sets the address of the screen with more about the subject, or <see langword="null"/> for no link.
	/// </summary>
	[Parameter]
	public string? Path { get; set; }

	/// <summary>
	/// Gets or sets the text of the link; needed when <see cref="Path"/> is set.
	/// </summary>
	[Parameter]
	public string LinkText { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the content under the heading.
	/// </summary>
	[Parameter]
	public RenderFragment? ChildContent { get; set; }
	#endregion
}
