namespace Veyra.Application.Features.Activity.CreateActivityPlan;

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
/// Purpose     : Handles <see cref="CreateActivityPlanCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="activity">The slots.</param>
/// <param name="calendar">The local date.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class CreateActivityPlanCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IActivityRepository activity,
	AccountCalendar calendar,
	IUnitOfWork unitOfWork)
	: ICommandHandler<CreateActivityPlanCommand, ActivityPlanView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<ActivityPlanView>> Handle(CreateActivityPlanCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Activity, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<ActivityPlanView>();
		}

		var today = await calendar.TodayAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var created = ActivityPlan.Create(context.AccountId, request.Slot, today);
		if (created.IsFailure)
		{
			return created.ForwardFailure<ActivityPlanView>();
		}

		activity.Add(created.Value);
		var saved = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return saved.IsFailure ? saved.ForwardFailure<ActivityPlanView>() : ActivityPlanView.From(created.Value);
	}
	#endregion
}
