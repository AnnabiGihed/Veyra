namespace Veyra.Application.Features.Scheduling.GetPlan;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="GetPlanQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">Stops work for a feature that is off.</param>
/// <param name="plans">The plan revisions.</param>
public sealed class GetPlanQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	ISchedulePlanRepository plans)
	: IQueryHandler<GetPlanQuery, PlanView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<PlanView>> Handle(GetPlanQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Sleep, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return Result.Failure<PlanView>(gate.Error, gate.ResultExceptionType);
		}

		var plan = await plans.FindActiveAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		if (plan is null)
		{
			return Result.Failure<PlanView>(ScheduleErrors.PlanNotFound, ResultExceptionType.NotFound);
		}

		var routines = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Routines, cancellationToken).ConfigureAwait(false);
		return PlanView.From(plan, routines.IsSuccess);
	}
	#endregion
}
