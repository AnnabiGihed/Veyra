namespace Veyra.Application.Features.Activity.DeleteGymRoutine;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Domain.Features.Activity;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Handles <see cref="DeleteGymRoutineCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="activity">The routines.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class DeleteGymRoutineCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IActivityRepository activity,
	IUnitOfWork unitOfWork)
	: ICommandHandler<DeleteGymRoutineCommand>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result> Handle(DeleteGymRoutineCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Activity, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate;
		}

		var routine = await activity.FindRoutineAsync(context.AccountId, new GymRoutineId(request.Id), cancellationToken).ConfigureAwait(false);
		if (routine is null)
		{
			return Result.Failure(ActivityErrors.RoutineNotFound, ResultExceptionType.NotFound);
		}

		activity.Remove(routine);
		return await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
