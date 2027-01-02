namespace Veyra.ViewModels.Progress;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : An exercise as it was done on one visit to the gym.
/// </summary>
/// <param name="Visit">The visit.</param>
/// <param name="Sets">The sets, at least one.</param>
/// <param name="Best">The best of the sets.</param>
public sealed record ExerciseTime(WorkoutVisit Visit, IReadOnlyList<ExerciseSet> Sets, ExerciseSet Best);
