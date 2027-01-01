namespace Veyra.Application.Features.Routines.ReorderRoutineTasks;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Veyra.Domain.Features.Routines;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Sets the order of the routine.
/// </summary>
/// <param name="Ids">Every active task in the new order.</param>
public sealed record ReorderRoutineTasksCommand(IReadOnlyList<Guid> Ids) : ICommand<IReadOnlyList<RoutineTaskView>>;
