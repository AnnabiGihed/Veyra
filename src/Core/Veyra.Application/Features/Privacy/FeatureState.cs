namespace Veyra.Application.Features.Privacy;

using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the state of one feature.
/// </summary>
/// <param name="Feature">The feature.</param>
/// <param name="IsActive">Whether it is on and may run.</param>
/// <param name="RequiredConsent">The purpose the person must consent to first, or <see langword="null"/> when none is needed.</param>
public sealed record FeatureState(VeyraFeature Feature, bool IsActive, ConsentPurpose? RequiredConsent);
