namespace Veyra.Application.Features.Routines.ArchiveRoutineTask;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Veyra.Domain.Features.Routines;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Removes a task from the routine.
/// </summary>
/// <param name="Id">The identifier of the routine task to archive.</param>
public sealed record ArchiveRoutineTaskCommand(Guid Id) : ICommand;
