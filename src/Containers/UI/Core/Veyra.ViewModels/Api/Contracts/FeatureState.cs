namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the state of one feature.
/// </summary>
/// <param name="Feature">The part of the app, such as sleep or meals.</param>
/// <param name="IsActive">Whether it is on and may run.</param>
/// <param name="RequiredConsent">The consent needed before it can be switched on, or <see langword="null"/>.</param>
public sealed record FeatureState(
	VeyraFeature Feature,
	bool IsActive,
	ConsentPurpose? RequiredConsent);
