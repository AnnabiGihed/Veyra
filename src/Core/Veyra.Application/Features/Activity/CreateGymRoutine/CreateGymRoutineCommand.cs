namespace Veyra.Application.Features.Activity.CreateGymRoutine;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Saves a new gym routine.
/// </summary>
/// <param name="Content">What the person filled in.</param>
public sealed record CreateGymRoutineCommand(RoutineContent Content) : ICommand<GymRoutineView>;
