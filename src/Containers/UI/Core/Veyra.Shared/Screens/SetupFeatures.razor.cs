namespace Veyra.Shared.Screens;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Lets the person choose what to use, which decides the other setup steps.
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
}
