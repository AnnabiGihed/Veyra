namespace Veyra.Application.Features.Scheduling.GetAlarms;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="GetAlarmsQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">Stops work for a feature that is off.</param>
/// <param name="plans">The plan revisions.</param>
/// <param name="clock">The clock.</param>
public sealed class GetAlarmsQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	ISchedulePlanRepository plans,
	TimeProvider clock)
	: IQueryHandler<GetAlarmsQuery, AlarmSchedule>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<AlarmSchedule>> Handle(GetAlarmsQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Sleep, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return Result.Failure<AlarmSchedule>(gate.Error, gate.ResultExceptionType);
		}

		var plan = await plans.FindActiveAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var now = clock.GetUtcNow();
		return plan is null
			? new AlarmSchedule(0, [])
			: new AlarmSchedule(plan.Revision, [.. plan.Alarms.Where(alarm => alarm.RingAtUtc > now).OrderBy(alarm => alarm.RingAtUtc).Select(AlarmView.From)]);
	}
	#endregion
}
