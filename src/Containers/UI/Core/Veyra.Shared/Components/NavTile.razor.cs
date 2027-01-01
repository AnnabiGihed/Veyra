namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Is a large link to a screen that belongs to the one shown.
/// </summary>
public sealed partial class NavTile
{
	#region Parameters
	/// <summary>
	/// Gets or sets the address of the screen.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public string Path { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the name of the symbol.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public string Icon { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the name of the screen.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public string Title { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the colour family.
	/// </summary>
	[Parameter]
	public Tone Tone { get; set; }
	#endregion
}
