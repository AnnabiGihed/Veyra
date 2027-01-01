namespace Veyra.Application.Features.Scheduling.GetPlanDay;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="GetPlanDayQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">Stops work for a feature that is off.</param>
/// <param name="plans">The plan revisions.</param>
public sealed class GetPlanDayQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	ISchedulePlanRepository plans)
	: IQueryHandler<GetPlanDayQuery, PlanDayView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<PlanDayView>> Handle(GetPlanDayQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Sleep, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return Result.Failure<PlanDayView>(gate.Error, gate.ResultExceptionType);
		}

		var plan = await FindServingAsync(request.Date, cancellationToken).ConfigureAwait(false);
		if (plan is null)
		{
			return Result.Failure<PlanDayView>(ScheduleErrors.PlanNotFound, ResultExceptionType.NotFound);
		}

		var day = plan.Days.FirstOrDefault(candidate => candidate.Date == request.Date);
		if (day is null)
		{
			return Result.Failure<PlanDayView>(ScheduleErrors.DayNotFound, ResultExceptionType.NotFound);
		}

		var routines = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Routines, cancellationToken).ConfigureAwait(false);
		var alarm = plan.Alarms.FirstOrDefault(candidate => candidate.Date == request.Date);
		return new PlanDayView(
			plan.Revision,
			routines.IsSuccess ? day : day.WithoutRoutines(),
			alarm is null ? null : AlarmView.From(alarm),
			routines.IsSuccess
				? [.. plan.Occurrences.Where(task => task.Date == request.Date).OrderBy(task => task.StartAtUtc).Select(OccurrenceView.From)]
				: []);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Finds the plan that answers for a date: the active one, or for an earlier day the newest revision that covered it.
	/// </summary>
	/// <param name="date">The date.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The plan, or null without any plan.</returns>
	private async Task<SchedulePlan?> FindServingAsync(DateOnly date, CancellationToken cancellationToken)
	{
		var active = await plans.FindActiveAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		if (active is null || active.Days.Any(day => day.Date == date))
		{
			return active;
		}

		var covering = await plans.ListCoveringAsync(context.AccountId, date, date, cancellationToken).ConfigureAwait(false);
		return covering.Count == 0 ? active : covering[^1];
	}
	#endregion
}
