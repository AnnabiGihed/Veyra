namespace Veyra.Shared.Screens;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Asks for work and sleep, and finishes once the plan with the alarms is confirmed.
/// </summary>
public partial class SetupSleep
{
	#region Parameters
	/// <summary>
	/// Gets or sets what happens after the step was saved.
	/// </summary>
	[Parameter]
	public EventCallback OnDone { get; set; }
	#endregion
}
