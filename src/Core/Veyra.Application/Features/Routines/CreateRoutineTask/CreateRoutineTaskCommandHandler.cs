namespace Veyra.Application.Features.Routines.CreateRoutineTask;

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
/// Purpose     : Handles <see cref="CreateRoutineTaskCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">Stops work for a feature that is off.</param>
/// <param name="tasks">The routine tasks.</param>
/// <param name="lists">Makes writes to the set take turns.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class CreateRoutineTaskCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IRoutineTaskRepository tasks,
	IRoutineListRepository lists,
	IUnitOfWork unitOfWork)
	: ICommandHandler<CreateRoutineTaskCommand, RoutineTaskView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<RoutineTaskView>> Handle(CreateRoutineTaskCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Routines, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return Result.Failure<RoutineTaskView>(gate.Error, gate.ResultExceptionType);
		}

		await lists.ClaimAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var active = await tasks.ListActiveAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		if (active.Count >= RoutineTask.MaximumActiveTasks)
		{
			return Result.Failure<RoutineTaskView>(RoutineErrors.LimitReached, ResultExceptionType.Conflict);
		}

		var position = active.Count == 0 ? 0 : active.Max(task => task.Position) + 1;
		var created = RoutineTask.Create(context.AccountId, request.Details, position);
		var checkedSet = created.IsSuccess ? RoutineDependencies.Check([.. active, created.Value]) : Result.Failure(created.Error, created.ResultExceptionType);
		if (checkedSet.IsFailure)
		{
			return Result.Failure<RoutineTaskView>(checkedSet.Error, checkedSet.ResultExceptionType);
		}

		tasks.Add(created.Value);
		var saved = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return saved.IsFailure ? Result.Failure<RoutineTaskView>(saved.Error, saved.ResultExceptionType) : RoutineTaskView.From(created.Value);
	}
	#endregion
}
