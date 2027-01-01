namespace Veyra.Application.Features.Routines.ArchiveRoutineTask;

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
/// Purpose     : Handles <see cref="ArchiveRoutineTaskCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">Stops work for a feature that is off.</param>
/// <param name="tasks">The routine tasks.</param>
/// <param name="lists">Makes writes to the set take turns.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class ArchiveRoutineTaskCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IRoutineTaskRepository tasks,
	IRoutineListRepository lists,
	IUnitOfWork unitOfWork)
	: ICommandHandler<ArchiveRoutineTaskCommand>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result> Handle(ArchiveRoutineTaskCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Routines, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return Result.Failure(gate.Error, gate.ResultExceptionType);
		}

		await lists.ClaimAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var active = await tasks.ListActiveAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var task = active.FirstOrDefault(candidate => candidate.Id.Value == request.Id);
		if (task is null)
		{
			return Result.Failure(RoutineErrors.NotFound, ResultExceptionType.NotFound);
		}

		if (active.Any(other => other.DependsOnId == task.Id))
		{
			return Result.Failure(RoutineErrors.HasDependents, ResultExceptionType.Conflict);
		}

		task.Archive();
		return await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
