namespace Veyra.Application.Features.Activity.ListActivityPlans;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="ListActivityPlansQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="activity">The slots.</param>
public sealed class ListActivityPlansQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IActivityRepository activity)
	: IQueryHandler<ListActivityPlansQuery, IReadOnlyList<ActivityPlanView>>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<IReadOnlyList<ActivityPlanView>>> Handle(ListActivityPlansQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Activity, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<IReadOnlyList<ActivityPlanView>>();
		}

		var plans = await activity.ListPlansAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		return plans.Select(ActivityPlanView.From).ToList();
	}
	#endregion
}
