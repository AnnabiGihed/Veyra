namespace Veyra.Web.Features.Shared.Components;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Edits one line of text with its label and, when the value is needed, its check.
/// </summary>
public partial class TextField
{
	#region Parameters
	/// <summary>
	/// Gets or sets the words of the label.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public string Label { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the name and identifier of the input.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the text.
	/// </summary>
	[Parameter]
	public string Value { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the announcement of a new text.
	/// </summary>
	[Parameter]
	public EventCallback<string> ValueChanged { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether the text may not be empty.
	/// </summary>
	[Parameter]
	public bool Required { get; set; }

	/// <summary>
	/// Gets or sets the longest text.
	/// </summary>
	[Parameter]
	public long? MaxLength { get; set; }

	/// <summary>
	/// Gets or sets the expression that a filled text must match, or nothing.
	/// </summary>
	[Parameter]
	public string? Pattern { get; set; }

	/// <summary>
	/// Gets or sets the words shown when the text does not match.
	/// </summary>
	[Parameter]
	public string PatternText { get; set; } = string.Empty;
	#endregion
}
