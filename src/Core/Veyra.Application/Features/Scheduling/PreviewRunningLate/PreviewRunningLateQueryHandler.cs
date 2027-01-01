namespace Veyra.Application.Features.Scheduling.PreviewRunningLate;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="PreviewRunningLateQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">Stops work for a feature that is off.</param>
/// <param name="plans">The plan revisions.</param>
public sealed class PreviewRunningLateQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	ISchedulePlanRepository plans)
	: IQueryHandler<PreviewRunningLateQuery, LateMorning>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<LateMorning>> Handle(PreviewRunningLateQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Sleep, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return Result.Failure<LateMorning>(gate.Error, gate.ResultExceptionType);
		}

		var plan = await plans.FindActiveAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		if (plan is null)
		{
			return Result.Failure<LateMorning>(ScheduleErrors.PlanNotFound, ResultExceptionType.NotFound);
		}

		var day = plan.Days.FirstOrDefault(candidate => candidate.Date == request.Date);
		if (day is null)
		{
			return Result.Failure<LateMorning>(ScheduleErrors.DayNotFound, ResultExceptionType.NotFound);
		}

		var routines = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Routines, cancellationToken).ConfigureAwait(false);
		var completed = plan.Occurrences.Where(task => task.Date == request.Date && task.CompletedAtUtc is not null).Select(task => task.TaskId).ToHashSet();
		return LateMorning.Preview(routines.IsSuccess ? day : day with { Tasks = [] }, completed, request.MinutesLate);
	}
	#endregion
}
