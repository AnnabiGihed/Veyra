namespace Veyra.Application.Features.Health;

using Microsoft.Extensions.Options;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lets a policy through when the configured approval names exactly its version and hash, or when unreviewed
///               use is allowed.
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
		var reviewed = string.Equals(approval.ApprovedVersion, policy.Version, StringComparison.Ordinal)
			&& string.Equals(approval.ApprovedContentHash, policy.CalculateContentHash(), StringComparison.OrdinalIgnoreCase)
			&& !string.IsNullOrWhiteSpace(approval.Reviewer)
			&& approval.ReviewedOn is not null;
		return reviewed || approval.AllowUnreviewed
			? new ApplicablePolicy(policy, reviewed)
			: Result.Failure<ApplicablePolicy>(HealthPolicyErrors.NotApproved, ResultExceptionType.Conflict);
	}
	#endregion
}
