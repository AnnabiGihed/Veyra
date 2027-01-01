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

	#region Private Helpers
	/// <summary>
	/// The attributes that name a control for a screen reader.
	/// </summary>
	/// <param name="text">The words a screen reader says for the control.</param>
	/// <returns>The attributes that give a control its accessible name.</returns>
	private static Dictionary<string, object> Label(string text) => new(StringComparer.Ordinal) { ["aria-label"] = text };
	#endregion
}
