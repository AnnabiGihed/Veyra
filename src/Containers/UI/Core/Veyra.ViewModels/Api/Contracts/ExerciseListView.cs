namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Everything to choose from in the gym.
/// </summary>
/// <param name="Exercises">The listed exercises.</param>
/// <param name="Workouts">The ready workouts.</param>
public sealed record ExerciseListView(IReadOnlyList<ExerciseView> Exercises, IReadOnlyList<WorkoutView> Workouts);
