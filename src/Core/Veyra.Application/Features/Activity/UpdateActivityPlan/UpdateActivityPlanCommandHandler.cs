namespace Veyra.Application.Features.Activity.UpdateActivityPlan;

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
/// Purpose     : Handles <see cref="UpdateActivityPlanCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="activity">The slots.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class UpdateActivityPlanCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IActivityRepository activity,
	IUnitOfWork unitOfWork)
	: ICommandHandler<UpdateActivityPlanCommand, ActivityPlanView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<ActivityPlanView>> Handle(UpdateActivityPlanCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Activity, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<ActivityPlanView>();
		}

		var plan = await activity.FindPlanAsync(context.AccountId, new ActivityPlanId(request.Id), cancellationToken).ConfigureAwait(false);
		if (plan is null)
		{
			return Result.Failure<ActivityPlanView>(ActivityErrors.PlanNotFound, ResultExceptionType.NotFound);
		}

		if (plan.Version != request.ExpectedVersion)
		{
			return Result.Failure<ActivityPlanView>(ActivityErrors.VersionMismatch, ResultExceptionType.Conflict);
		}

		var updated = plan.Update(request.Slot);
		if (updated.IsFailure)
		{
			return updated.ForwardFailure<ActivityPlanView>();
		}

		var saved = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return saved.IsFailure ? saved.ForwardFailure<ActivityPlanView>() : ActivityPlanView.From(plan);
	}
	#endregion
}
