namespace Veyra.Application.Features.Routines.ReorderRoutineTasks;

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
/// Purpose     : Handles <see cref="ReorderRoutineTasksCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">Stops work for a feature that is off.</param>
/// <param name="tasks">The routine tasks.</param>
/// <param name="lists">Makes writes to the set take turns.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class ReorderRoutineTasksCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IRoutineTaskRepository tasks,
	IRoutineListRepository lists,
	IUnitOfWork unitOfWork)
	: ICommandHandler<ReorderRoutineTasksCommand, IReadOnlyList<RoutineTaskView>>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<IReadOnlyList<RoutineTaskView>>> Handle(ReorderRoutineTasksCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Routines, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return Result.Failure<IReadOnlyList<RoutineTaskView>>(gate.Error, gate.ResultExceptionType);
		}

		await lists.ClaimAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var active = await tasks.ListActiveAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var byId = active.ToDictionary(task => task.Id.Value);
		if (request.Ids.Count != byId.Count || request.Ids.Distinct().Count() != byId.Count || !request.Ids.All(byId.ContainsKey))
		{
			return Result.Failure<IReadOnlyList<RoutineTaskView>>(RoutineErrors.OrderIncomplete, ResultExceptionType.ValidationError);
		}

		for (var position = 0; position < request.Ids.Count; position++)
		{
			byId[request.Ids[position]].MoveTo(position);
		}

		var saved = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return saved.IsFailure ? Result.Failure<IReadOnlyList<RoutineTaskView>>(saved.Error, saved.ResultExceptionType) : Result.Success<IReadOnlyList<RoutineTaskView>>([.. request.Ids.Select(id => RoutineTaskView.From(byId[id]))]);
	}
	#endregion
}
