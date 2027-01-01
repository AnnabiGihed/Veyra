namespace Veyra.Application.Features.Health.GetCurrentTarget;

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
/// Purpose     : Handles <see cref="GetCurrentTargetQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="policyGate">The usable policy.</param>
/// <param name="targets">The targets.</param>
public sealed class GetCurrentTargetQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IHealthPolicyGate policyGate,
	INutritionTargetRepository targets)
	: IQueryHandler<GetCurrentTargetQuery, TargetView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<TargetView>> Handle(GetCurrentTargetQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.HealthProfile, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<TargetView>();
		}

		var policy = policyGate.Current();
		if (policy.IsFailure)
		{
			return policy.ForwardFailure<TargetView>();
		}

		var active = await targets.ListAsync(context.AccountId, TargetStatus.Active, cancellationToken).ConfigureAwait(false);
		return active.Count == 0
			? Result.Failure<TargetView>(NutritionTargetErrors.NotFound, ResultExceptionType.NotFound)
			: TargetView.From(active[0]);
	}
	#endregion
}
