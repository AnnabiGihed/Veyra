namespace Veyra.Application.Features.Sleep.GetSleepWeek;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Scheduling;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Scheduling;
using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="GetSleepWeekQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">Stops work for a feature that is off.</param>
/// <param name="logs">The logged nights.</param>
/// <param name="plans">The plan revisions.</param>
public sealed class GetSleepWeekQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	ISleepLogRepository logs,
	ISchedulePlanRepository plans)
	: IQueryHandler<GetSleepWeekQuery, SleepWeek>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<SleepWeek>> Handle(GetSleepWeekQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Sleep, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return Result.Failure<SleepWeek>(gate.Error, gate.ResultExceptionType);
		}

		var previous = request.Monday.AddDays(-SleepSettings.DaysPerWeek);
		var last = request.Monday.AddDays(SleepSettings.DaysPerWeek - 1);
		var nights = await logs.ListAsync(context.AccountId, previous, last, cancellationToken).ConfigureAwait(false);
		var revisions = await plans.ListCoveringAsync(context.AccountId, previous, last, cancellationToken).ConfigureAwait(false);
		var planned = PlannedNights(revisions);
		return new SleepWeek(
			SleepWeekSummary.From(request.Monday, nights, planned),
			SleepWeekSummary.From(previous, nights, planned));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Takes each date from the newest revision that covers it.
	/// </summary>
	/// <param name="revisions">The revisions, oldest first.</param>
	/// <returns>The planned nights with an alarm.</returns>
	private static List<PlannedNight> PlannedNights(IReadOnlyList<SchedulePlan> revisions) =>
		revisions.SelectMany(plan => plan.Days)
			.GroupBy(day => day.Date)
			.Select(date => date.Last())
			.Where(day => day.WakeAtUtc is not null)
			.Select(day => new PlannedNight(day.Date, day.SleepMinutes))
			.ToList();
	#endregion
}
