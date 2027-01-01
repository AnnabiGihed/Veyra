namespace Veyra.Application.Features.Activity.GetExerciseList;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : The exercises and ready workouts, named in the language of the account.
/// </summary>
/// <param name="Exercises">Every exercise, grouped by the part of the body.</param>
/// <param name="Workouts">The ready workouts.</param>
public sealed record ExerciseListView(IReadOnlyList<ExerciseView> Exercises, IReadOnlyList<WorkoutView> Workouts);
