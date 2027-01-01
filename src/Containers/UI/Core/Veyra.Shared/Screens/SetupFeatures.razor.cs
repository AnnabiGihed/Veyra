namespace Veyra.Shared.Screens;

using Microsoft.AspNetCore.Components;
using Veyra.Shared.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Asks for the name and lets the person choose what to use, which decides the other setup steps.
/// </summary>
public partial class SetupFeatures
{
	#region Parameters
	/// <summary>
	/// Gets or sets what happens after the step was saved.
	/// </summary>
	[Parameter]
	public EventCallback OnDone { get; set; }
	#endregion

	#region Fields
	/// <summary>
	/// The part that asks for the name.
	/// </summary>
	private SetupName? name;

	/// <summary>
	/// Whether a click is being handled. A second one would save the name twice and pass the step twice.
	/// </summary>
	private bool isFinishing;
	#endregion

	#region Event Handlers
	/// <summary>
	/// Saves the name and goes on. A name that could not be saved keeps the step open, with the reason.
	/// </summary>
	/// <returns>A task that completes when the click was handled.</returns>
	private async Task DoneAsync()
	{
		if (isFinishing)
		{
			return;
		}

		isFinishing = true;
		try
		{
			if (name is null || await name.SaveAsync())
			{
				await OnDone.InvokeAsync();
			}
		}
		finally
		{
			isFinishing = false;
		}
	}
	#endregion
}
