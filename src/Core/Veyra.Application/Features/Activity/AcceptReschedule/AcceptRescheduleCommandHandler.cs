namespace Veyra.Application.Features.Activity.AcceptReschedule;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Activity;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="AcceptRescheduleCommand"/> by computing today's suggestion again.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="activity">The activity.</param>
/// <param name="calendar">Tells the local date of the account.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AcceptRescheduleCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IActivityRepository activity,
	AccountCalendar calendar,
	IUnitOfWork unitOfWork)
	: ICommandHandler<AcceptRescheduleCommand, ActivityPlanView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<ActivityPlanView>> Handle(AcceptRescheduleCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Activity, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<ActivityPlanView>();
		}

		var plan = await activity.FindPlanAsync(context.AccountId, new ActivityPlanId(request.PlanId), cancellationToken).ConfigureAwait(false);
		if (plan is null)
		{
			return Result.Failure<ActivityPlanView>(ActivityErrors.PlanNotFound, ResultExceptionType.NotFound);
		}

		var today = await calendar.TodayAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var accepted = plan.Accept(
			new RescheduleSuggestion(request.PlanId, request.MissedOn, request.SuggestedOn),
			await ReadWeekAsync(today, cancellationToken).ConfigureAwait(false),
			today);
		if (accepted.IsFailure)
		{
			return accepted.ForwardFailure<ActivityPlanView>();
		}

		var stored = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return stored.IsSuccess ? ActivityPlanView.From(plan) : stored.ForwardFailure<ActivityPlanView>();
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads what a suggestion is computed from.
	/// </summary>
	/// <param name="today">The local date.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The plans, sessions and pauses.</returns>
	private async Task<ActivityWeek> ReadWeekAsync(DateOnly today, CancellationToken cancellationToken) =>
		new(
			await activity.ListPlansAsync(context.AccountId, cancellationToken).ConfigureAwait(false),
			await activity.ListSessionsAsync(context.AccountId, today.AddDays(-Rescheduling.ReachDays), today.AddDays(Rescheduling.ReachDays), cancellationToken).ConfigureAwait(false),
			await activity.ListPausesAsync(context.AccountId, cancellationToken).ConfigureAwait(false));
	#endregion
}
