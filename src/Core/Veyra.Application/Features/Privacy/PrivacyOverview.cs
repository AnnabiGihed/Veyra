namespace Veyra.Application.Features.Privacy;

using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries every feature and purpose with its state, so that a client needs no list of its own.
/// </summary>
/// <param name="Features">The features in a fixed order.</param>
/// <param name="Consents">The purposes in a fixed order.</param>
/// <param name="Version">The version of the settings.</param>
public sealed record PrivacyOverview(IReadOnlyList<FeatureState> Features, IReadOnlyList<ConsentState> Consents, int Version)
{
	#region Factory Methods
	/// <summary>
	/// Maps the settings.
	/// </summary>
	/// <param name="settings">The settings.</param>
	/// <returns>The state of every feature and purpose.</returns>
	public static PrivacyOverview From(PrivacySettings settings)
	{
		ArgumentNullException.ThrowIfNull(settings);
		var features = Enum.GetValues<VeyraFeature>()
			.Select(feature => new FeatureState(feature, settings.IsActive(feature), PrivacySettings.RequiredConsent(feature)))
			.ToList();
		var consents = Enum.GetValues<ConsentPurpose>()
			.Select(purpose => (Purpose: purpose, Record: settings.Consents.FirstOrDefault(consent => consent.Purpose == purpose && consent.IsActive)))
			.Select(entry => new ConsentState(
				entry.Purpose,
				entry.Record is not null,
				entry.Record?.GivenAtUtc,
				PrivacySettings.CurrentTextVersion,
				entry.Record?.IsForEarlierText ?? false))
			.ToList();
		return new PrivacyOverview(features, consents, settings.Version);
	}
	#endregion
}
