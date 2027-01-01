namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;
using Veyra.ViewModels.Localization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says under a locked field that its saved value needs a newer app, so the person knows why it is locked
///               and that saving is refused.
/// </summary>
public partial class UpdateNotice
{
	#region Injected Services
	/// <summary>
	/// Gets or sets the texts.
	/// </summary>
	[Inject]
	private ILocalizer Words { get; set; } = default!; // Set by the renderer before use.
	#endregion

	#region Parameters
	/// <summary>
	/// Gets or sets a value indicating whether the field above holds a value this version does not know.
	/// </summary>
	[Parameter]
	public bool When { get; set; }
	#endregion
}
