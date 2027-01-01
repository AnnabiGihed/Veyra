namespace Veyra.Web.Features.Shared.Components;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Ends a form with its save and cancel buttons.
/// </summary>
public partial class FormButtons
{
	#region Parameters
	/// <summary>
	/// Gets or sets the words of the save button.
	/// </summary>
	[Parameter]
	public string Submit { get; set; } = "Save";

	/// <summary>
	/// Gets or sets a value indicating whether the form is being saved.
	/// </summary>
	[Parameter]
	public bool IsBusy { get; set; }

	/// <summary>
	/// Gets or sets the request to leave the form.
	/// </summary>
	[Parameter]
	public EventCallback Cancel { get; set; }
	#endregion
}
