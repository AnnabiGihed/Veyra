namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Tells which setup step is shown and takes the focus, because the button of the step before was at the
///               bottom of the page. Give each step its own instance with a key.
/// </summary>
public partial class SetupProgress
{
	#region Parameters
	/// <summary>
	/// Gets or sets the number of the step, starting at one.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public int Position { get; set; }

	/// <summary>
	/// Gets or sets how many steps there are.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public int Total { get; set; }

	/// <summary>
	/// Gets or sets what opens the step before this one; the first step has none.
	/// </summary>
	[Parameter]
	public EventCallback OnBack { get; set; }
	#endregion

	#region Fields
	/// <summary>
	/// The line, which gets the focus.
	/// </summary>
	private ElementReference line;
	#endregion

	#region Lifecycle Methods
	/// <summary>
	/// Moves the focus to the top of the new step.
	/// </summary>
	/// <param name="firstRender">Whether the step has just appeared.</param>
	/// <returns>A task that completes when the focus moved.</returns>
	protected override async Task OnAfterRenderAsync(bool firstRender)
	{
		if (firstRender)
		{
			await line.FocusAsync();
		}
	}
	#endregion
}
