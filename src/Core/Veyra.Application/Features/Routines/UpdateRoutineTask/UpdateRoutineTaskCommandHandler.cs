namespace Veyra.Application.Features.Routines.UpdateRoutineTask;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Routines;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="UpdateRoutineTaskCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">Stops work for a feature that is off.</param>
/// <param name="tasks">The routine tasks.</param>
/// <param name="lists">Makes writes to the set take turns.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class UpdateRoutineTaskCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IRoutineTaskRepository tasks,
	IRoutineListRepository lists,
	IUnitOfWork unitOfWork)
	: ICommandHandler<UpdateRoutineTaskCommand, RoutineTaskView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<RoutineTaskView>> Handle(UpdateRoutineTaskCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Routines, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return Result.Failure<RoutineTaskView>(gate.Error, gate.ResultExceptionType);
		}

		await lists.ClaimAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var active = await tasks.ListActiveAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var task = active.FirstOrDefault(candidate => candidate.Id.Value == request.Id);
		if (task is null)
		{
			return Result.Failure<RoutineTaskView>(RoutineErrors.NotFound, ResultExceptionType.NotFound);
		}

		var updated = task.Update(request.Details);
		var checkedSet = updated.IsSuccess ? RoutineDependencies.Check([.. active]) : updated;
		if (checkedSet.IsFailure)
		{
			return Result.Failure<RoutineTaskView>(checkedSet.Error, checkedSet.ResultExceptionType);
		}

		var saved = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return saved.IsFailure ? Result.Failure<RoutineTaskView>(saved.Error, saved.ResultExceptionType) : RoutineTaskView.From(task);
	}
	#endregion
}
