namespace Veyra.Application.Features.Privacy;

using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Answers from the stored choices, so that a change applies to work that is already queued.
/// </summary>
/// <param name="settings">The feature choices and consents.</param>
public sealed class FeatureGate(IPrivacySettingsRepository settings) : IFeatureGate
{
	#region IFeatureGate Implementation
	/// <inheritdoc />
	public async Task<Result> EnsureActiveAsync(AccountId accountId, VeyraFeature feature, CancellationToken cancellationToken)
	{
		var choices = await settings.FindByIdAsync(accountId, cancellationToken).ConfigureAwait(false);
		return choices?.IsActive(feature) == true
			? Result.Success()
			: Result.Failure(PrivacyErrors.FeatureDisabled, ResultExceptionType.AccessDenied);
	}
	#endregion
}
