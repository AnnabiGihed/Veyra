namespace Veyra.Application.Features.Scheduling.PreviewLateNight;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="PreviewLateNightQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">Stops work for a feature that is off.</param>
/// <param name="plans">The plan revisions.</param>
public sealed class PreviewLateNightQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	ISchedulePlanRepository plans)
	: IQueryHandler<PreviewLateNightQuery, LateNight>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<LateNight>> Handle(PreviewLateNightQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Sleep, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return Result.Failure<LateNight>(gate.Error, gate.ResultExceptionType);
		}

		var plan = await plans.FindActiveAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		if (plan is null)
		{
			return Result.Failure<LateNight>(ScheduleErrors.PlanNotFound, ResultExceptionType.NotFound);
		}

		return LateNight.At(plan.Days, request.At) is { } impact
			? impact
			: Result.Failure<LateNight>(ScheduleErrors.NoUpcomingAlarm, ResultExceptionType.NotFound);
	}
	#endregion
}
