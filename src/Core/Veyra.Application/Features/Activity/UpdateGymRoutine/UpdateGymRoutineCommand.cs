namespace Veyra.Application.Features.Activity.UpdateGymRoutine;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Changes a gym routine.
/// </summary>
/// <param name="Id">The routine.</param>
/// <param name="Content">The new content.</param>
/// <param name="ExpectedVersion">The version that was read.</param>
public sealed record UpdateGymRoutineCommand(Guid Id, RoutineContent Content, int ExpectedVersion) : ICommand<GymRoutineView>;
