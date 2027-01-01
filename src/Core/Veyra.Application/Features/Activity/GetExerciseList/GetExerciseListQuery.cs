namespace Veyra.Application.Features.Activity.GetExerciseList;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Asks for the exercises and ready workouts to choose from.
/// </summary>
public sealed record GetExerciseListQuery : IQuery<ExerciseListView>;
