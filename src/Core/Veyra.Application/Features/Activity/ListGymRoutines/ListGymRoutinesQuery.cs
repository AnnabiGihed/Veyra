namespace Veyra.Application.Features.Activity.ListGymRoutines;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Asks for the saved gym routines.
/// </summary>
public sealed record ListGymRoutinesQuery : IQuery<IReadOnlyList<GymRoutineView>>;
