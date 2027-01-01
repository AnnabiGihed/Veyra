namespace Veyra.Application.Features.Health;

using Microsoft.Extensions.Options;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lets a policy through when the configured approval, or the owner's acceptance as general estimates, names
///               exactly its version and hash, or when unreviewed use is allowed.
/// </summary>
/// <param name="options">The approval.</param>
public sealed class HealthPolicyGate(IOptions<HealthPolicyOptions> options) : IHealthPolicyGate
{
	#region IHealthPolicyGate Implementation
	/// <inheritdoc />
	public Result<ApplicablePolicy> Current()
	{
		var approval = options.Value;
		var policy = HealthPolicy.Draft;
		var reviewed = Names(policy, approval.ApprovedVersion, approval.ApprovedContentHash)
			&& !string.IsNullOrWhiteSpace(approval.Reviewer)
			&& approval.ReviewedOn is not null;
		var accepted = Names(policy, approval.AcceptedUnreviewedVersion, approval.AcceptedUnreviewedHash);
		return reviewed || accepted || approval.AllowUnreviewed
			? new ApplicablePolicy(policy, reviewed)
			: Result.Failure<ApplicablePolicy>(HealthPolicyErrors.NotApproved, ResultExceptionType.Conflict);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks whether a configured decision is about these exact numbers.
	/// </summary>
	/// <param name="policy">The numbers in use.</param>
	/// <param name="version">The version the decision names.</param>
	/// <param name="contentHash">The hash the decision names.</param>
	/// <returns><see langword="true"/> when both match.</returns>
	private static bool Names(HealthPolicy policy, string? version, string? contentHash) =>
		string.Equals(version, policy.Version, StringComparison.Ordinal)
		&& string.Equals(contentHash, policy.CalculateContentHash(), StringComparison.OrdinalIgnoreCase);
	#endregion
}
