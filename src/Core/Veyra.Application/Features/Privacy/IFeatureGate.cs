namespace Veyra.Application.Features.Privacy;

using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stops work for features that a person switched off or for which consent is missing. Every private use case
///               and background effect asks it first.
/// </summary>
public interface IFeatureGate
{
	#region Methods
	/// <summary>
	/// Checks that a feature may run for an account.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="feature">The feature.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Success, or an access-denied failure with <see cref="PrivacyErrors.FeatureDisabled"/>.</returns>
	Task<Result> EnsureActiveAsync(AccountId accountId, VeyraFeature feature, CancellationToken cancellationToken);
	#endregion
}
