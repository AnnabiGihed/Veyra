namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;
using Veyra.ViewModels.Localization;
using Veyra.ViewModels.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists the consents and features with their switches, for onboarding and settings.
/// </summary>
public partial class FeatureChoices
{
	#region Injected Services
	/// <summary>
	/// Gets or sets the words of the app.
	/// </summary>
	[Inject]
	private ILocalizer Words { get; set; } = default!; // Set by the renderer before use.
	#endregion

	#region Parameters
	/// <summary>
	/// Gets or sets the view model.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public PrivacyViewModel Model { get; set; } = default!; // Required by every caller.
	#endregion
}
