namespace Veyra.Shared.Screens;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Asks for the body data and the answer to the daily target calculated from it.
/// </summary>
public partial class SetupBody
{
	#region Parameters
	/// <summary>
	/// Gets or sets what happens after the step was saved.
	/// </summary>
	[Parameter]
	public EventCallback OnDone { get; set; }
	#endregion

	#region Event Handlers
	/// <summary>
	/// Saves the data; the step is only done at once when no target can be proposed.
	/// </summary>
	/// <returns>A task that completes when the answer was handled.</returns>
	private async Task SaveAsync()
	{
		if (await Model.SaveAndProposeAsync(Cancel))
		{
			await OnDone.InvokeAsync();
		}
	}
	#endregion
}
