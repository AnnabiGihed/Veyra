namespace Veyra.Shared.Screens;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Asks for what the suggested meals have to respect.
/// </summary>
public partial class SetupMeals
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
	/// Saves the preferences and moves on when the server took them.
	/// </summary>
	/// <returns>A task that completes when the answer was handled.</returns>
	private async Task SaveAsync()
	{
		if (await Model.SaveAsync(Cancel))
		{
			await OnDone.InvokeAsync();
		}
	}
	#endregion
}
