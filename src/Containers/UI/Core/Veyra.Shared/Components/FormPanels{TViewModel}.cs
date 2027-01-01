namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;
using Veyra.ViewModels.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Shares what the forms need that appear both on their own screen and in the guided setup. The screen around
///               the form owns the view model and redraws the form with itself.
/// </summary>
/// <typeparam name="TViewModel">The view model of the screen around the form.</typeparam>
public abstract class FormPanels<TViewModel> : WordedComponent
	where TViewModel : ScreenViewModel
{
	#region Parameters
	/// <summary>
	/// Gets or sets the view model the fields are bound to.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public TViewModel Model { get; set; } = default!; // Required by every caller.

	/// <summary>
	/// Gets or sets the token that is cancelled when the screen closes.
	/// </summary>
	[Parameter]
	public CancellationToken Cancel { get; set; }
	#endregion
}
