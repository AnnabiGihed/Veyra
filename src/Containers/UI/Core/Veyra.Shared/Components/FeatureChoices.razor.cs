namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;
using Veyra.ViewModels.Api.Contracts;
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
	/// Lists the consents to show. Reminders near a shop are not delivered yet, so nobody is asked for them; a consent given
	/// earlier stays listed, because it must be possible to withdraw it.
	/// </summary>
	/// <param name="overview">What the server offers.</param>
	/// <returns>The consents.</returns>
	private static IEnumerable<ConsentState> OfferedConsents(PrivacyOverview overview) =>
		overview.Consents.Where(consent => consent.Purpose != ConsentPurpose.LocationReminders || consent.IsGiven);

	/// <summary>
	/// Lists the features to show, without reminders near a shop unless they were switched on earlier.
	/// </summary>
	/// <param name="overview">What the server offers.</param>
	/// <returns>The features.</returns>
	private static IEnumerable<FeatureState> OfferedFeatures(PrivacyOverview overview) =>
		overview.Features.Where(feature => feature.Feature != VeyraFeature.LocationReminders || feature.IsActive);
	#endregion
}
