namespace Veyra.Application.Features.Routines.CreateRoutineTask;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Veyra.Domain.Features.Routines;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Adds a task to the routine.
/// </summary>
/// <param name="Details">The details.</param>
public sealed record CreateRoutineTaskCommand(RoutineTaskDetails Details) : ICommand<RoutineTaskView>;
