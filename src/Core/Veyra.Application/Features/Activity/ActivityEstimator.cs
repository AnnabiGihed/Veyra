namespace Veyra.Application.Features.Activity;

using Veyra.Application.Features.Health;
using Veyra.Application.Features.Privacy;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Activity;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Estimates the energy of an activity, only when the person shares the weight and the policy is usable.
/// </summary>
/// <param name="weights">The weights.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="policyGate">The usable policy.</param>
public sealed class ActivityEstimator(IWeightRepository weights, IFeatureGate featureGate, IHealthPolicyGate policyGate)
{
	#region Public Methods
	/// <summary>
	/// Estimates the energy.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="kind">The kind.</param>
	/// <param name="minutes">The duration.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The kilocalories, or null.</returns>
	public async Task<int?> EstimateAsync(AccountId accountId, ActivityKind kind, int minutes, CancellationToken cancellationToken)
	{
		var policy = policyGate.Current();
		var shared = await featureGate.EnsureActiveAsync(accountId, VeyraFeature.HealthProfile, cancellationToken).ConfigureAwait(false);
		if (policy.IsFailure || shared.IsFailure)
		{
			return null;
		}

		var latest = await weights.FindLatestAsync(accountId, cancellationToken).ConfigureAwait(false);
		return latest is null ? null : EnergyEstimate.Kcal(kind, minutes, latest.WeightKg, policy.Value.Policy);
	}

	/// <summary>
	/// Gives the policy under which estimates may be shown.
	/// </summary>
	/// <returns>The policy, or null.</returns>
	public ApplicablePolicy? Visible()
	{
		var policy = policyGate.Current();
		return policy.IsSuccess ? policy.Value : null;
	}
	#endregion
}
