namespace Veyra.Application.Features.Routines.ListRoutineTasks;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Veyra.Domain.Features.Routines;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists the routine.
/// </summary>
public sealed record ListRoutineTasksQuery() : IQuery<IReadOnlyList<RoutineTaskView>>;
