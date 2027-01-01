namespace Veyra.Application.Features.Health.GetWeightTrend;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Health;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="GetWeightTrendQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="weights">The weights.</param>
/// <param name="policyGate">Refuses a smoothed value under an unapproved policy.</param>
public sealed class GetWeightTrendQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IWeightRepository weights,
	IHealthPolicyGate policyGate)
	: IQueryHandler<GetWeightTrendQuery, IReadOnlyList<WeightTrendPoint>>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<IReadOnlyList<WeightTrendPoint>>> Handle(GetWeightTrendQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.HealthProfile, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<IReadOnlyList<WeightTrendPoint>>();
		}

		var policy = policyGate.Current();
		if (policy.IsFailure)
		{
			return policy.ForwardFailure<IReadOnlyList<WeightTrendPoint>>();
		}

		var entries = await weights.ListAsync(context.AccountId, request.From, request.To, cancellationToken).ConfigureAwait(false);
		return Result.Success(WeightTrend.Calculate(entries, policy.Value.Policy));
	}
	#endregion
}
