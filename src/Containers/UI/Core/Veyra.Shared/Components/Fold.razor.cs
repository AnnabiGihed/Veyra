namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Keeps a form or rarely changed settings closed under one line until the person wants them.
/// </summary>
public sealed partial class Fold
{
	#region Parameters
	/// <summary>
	/// Gets or sets the line that opens the content.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public string Title { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the name of the symbol before the title, or <see langword="null"/> for none.
	/// </summary>
	[Parameter]
	public string? Icon { get; set; }

	/// <summary>
	/// Gets or sets further classes.
	/// </summary>
	[Parameter]
	public string? Class { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether the content starts open. The person can open and close it at any time.
	/// </summary>
	[Parameter]
	public bool IsOpen { get; set; }

	/// <summary>
	/// Gets or sets the record that the form inside changes, or <see langword="null"/> while it adds a new one. Each record
	/// that is chosen opens the form and brings it into view, because the list it was chosen from can be far away.
	/// </summary>
	[Parameter]
	public object? Edited { get; set; }

	/// <summary>
	/// Gets or sets the content.
	/// </summary>
	[Parameter]
	public RenderFragment? ChildContent { get; set; }
	#endregion

	#region Fields
	/// <summary>
	/// The line that takes the focus when a record is chosen.
	/// </summary>
	private ElementReference summary;

	/// <summary>
	/// The record that was already brought into view.
	/// </summary>
	private object? shown;
	#endregion

	#region Lifecycle Methods
	/// <inheritdoc />
	protected override async Task OnAfterRenderAsync(bool firstRender)
	{
		if (ReferenceEquals(Edited, shown))
		{
			return;
		}

		shown = Edited;
		if (Edited is not null)
		{
			await summary.FocusAsync();
		}
	}
	#endregion
}
