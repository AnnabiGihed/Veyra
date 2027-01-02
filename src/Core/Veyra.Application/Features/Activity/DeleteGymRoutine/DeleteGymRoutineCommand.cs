namespace Veyra.Application.Features.Activity.DeleteGymRoutine;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Removes a gym routine.
/// </summary>
/// <param name="Id">The routine.</param>
public sealed record DeleteGymRoutineCommand(Guid Id) : ICommand;
