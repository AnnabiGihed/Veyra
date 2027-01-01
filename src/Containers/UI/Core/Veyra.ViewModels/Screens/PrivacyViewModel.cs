namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Drafts;
using Veyra.ViewModels.Privacy;
using Veyra.ViewModels.Synchronization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Drives the choice of features and consents, used by onboarding and settings.
/// </summary>
/// <param name="services">The shared services.</param>
/// <param name="synchronizer">Applies the change to alarms and reminders at once.</param>
/// <param name="drafts">Ends a night that began when sleep is switched off.</param>
public sealed class PrivacyViewModel(ScreenServices services, IDeviceSynchronizer synchronizer, IDraftStore drafts) : ScreenViewModel(services)
{
	#region Properties
	/// <summary>
	/// Gets the features and consents.
	/// </summary>
	public PrivacyOverview? Overview { get; private set; }
	#endregion

	#region Public Methods
	/// <summary>
	/// Tells whether the app's consent text is the version the server expects.
	/// </summary>
	/// <param name="consent">The consent and the version the person read.</param>
	/// <returns>Whether it can be accepted here.</returns>
	public static bool CanAccept(ConsentState consent)
	{
		ArgumentNullException.ThrowIfNull(consent);
		return string.Equals(consent.CurrentTextVersion, ConsentTexts.Version, StringComparison.Ordinal);
	}

	/// <summary>
	/// Switches a feature on or off.
	/// </summary>
	/// <param name="feature">The part of the app to switch.</param>
	/// <param name="isOn">The wanted state.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the screen is up to date.</returns>
	public Task SetFeatureAsync(VeyraFeature feature, bool isOn, CancellationToken cancellationToken) =>
		SaveAsync(isOn ? Endpoints.EnableFeature(feature) : Endpoints.DisableFeature(feature), cancellationToken);

	/// <summary>
	/// Gives or withdraws the consent for a purpose.
	/// </summary>
	/// <param name="purpose">What the consent is for.</param>
	/// <param name="isGiven">The wanted state.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the screen is up to date.</returns>
	public Task SetConsentAsync(ConsentPurpose purpose, bool isGiven, CancellationToken cancellationToken) =>
		SaveAsync(
			isGiven ? Endpoints.GiveConsent(purpose, new GiveConsentRequest(ConsentTexts.Version)) : Endpoints.WithdrawConsent(purpose),
			cancellationToken);
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override bool HasContent => Overview is not null;

	/// <inheritdoc />
	protected override async Task LoadCoreAsync(CancellationToken cancellationToken) =>
		Overview = await ReadAsync(Endpoints.Privacy(), cancellationToken).ConfigureAwait(false);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Sends a privacy change and shows the overview that comes back.
	/// </summary>
	/// <param name="request">The call that returns the overview.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the returned choices are on screen.</returns>
	private async Task SaveAsync(ApiRequest<PrivacyOverview> request, CancellationToken cancellationToken)
	{
		var result = await ChangeAsync(request, cancellationToken).ConfigureAwait(false);
		if (result.Value is null)
		{
			return;
		}

		Overview = result.Value;
		Notify();
		await Services.Cache.WriteAsync(Endpoints.Privacy().Path, result.Value, cancellationToken).ConfigureAwait(false);

		// Without sleep nothing would show the night any more, and it would go on silencing the reminders.
		if (result.Value.Features.Any(state => state is { Feature: VeyraFeature.Sleep, IsActive: false }))
		{
			await drafts.UpdateAsync(state => state with { Night = null }, cancellationToken).ConfigureAwait(false);
		}

		await synchronizer.SynchronizeAsync(cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
