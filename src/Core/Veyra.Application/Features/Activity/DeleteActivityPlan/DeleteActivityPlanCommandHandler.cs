namespace Veyra.Application.Features.Activity.DeleteActivityPlan;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Domain.Features.Activity;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="DeleteActivityPlanCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="activity">The slots.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class DeleteActivityPlanCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IActivityRepository activity,
	IUnitOfWork unitOfWork)
	: ICommandHandler<DeleteActivityPlanCommand>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result> Handle(DeleteActivityPlanCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Activity, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate;
		}

		var plan = await activity.FindPlanAsync(context.AccountId, new ActivityPlanId(request.Id), cancellationToken).ConfigureAwait(false);
		if (plan is null)
		{
			return Result.Failure(ActivityErrors.PlanNotFound, ResultExceptionType.NotFound);
		}

		activity.Remove(plan);
		return await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
