namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries every feature and purpose with its state, so that a client needs no list of its own.
/// </summary>
/// <param name="Features">The features in a fixed order.</param>
/// <param name="Consents">The purposes in a fixed order.</param>
/// <param name="Version">The version of the settings.</param>
public sealed record PrivacyOverview(
	IReadOnlyList<FeatureState> Features,
	IReadOnlyList<ConsentState> Consents,
	int Version);
