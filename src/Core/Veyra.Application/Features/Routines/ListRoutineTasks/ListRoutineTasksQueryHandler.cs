namespace Veyra.Application.Features.Routines.ListRoutineTasks;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Routines;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="ListRoutineTasksQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">Stops work for a feature that is off.</param>
/// <param name="tasks">The routine tasks.</param>
public sealed class ListRoutineTasksQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IRoutineTaskRepository tasks)
	: IQueryHandler<ListRoutineTasksQuery, IReadOnlyList<RoutineTaskView>>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<IReadOnlyList<RoutineTaskView>>> Handle(ListRoutineTasksQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Routines, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return Result.Failure<IReadOnlyList<RoutineTaskView>>(gate.Error, gate.ResultExceptionType);
		}

		var active = await tasks.ListActiveAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		return Result.Success<IReadOnlyList<RoutineTaskView>>([.. active.Select(RoutineTaskView.From)]);
	}
	#endregion
}
