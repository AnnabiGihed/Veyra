namespace Veyra.Application.Features.Routines.UpdateRoutineTask;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Veyra.Domain.Features.Routines;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Changes a routine task.
/// </summary>
/// <param name="Id">The identifier of the routine task to change.</param>
/// <param name="Details">The new details.</param>
public sealed record UpdateRoutineTaskCommand(Guid Id, RoutineTaskDetails Details) : ICommand<RoutineTaskView>;
