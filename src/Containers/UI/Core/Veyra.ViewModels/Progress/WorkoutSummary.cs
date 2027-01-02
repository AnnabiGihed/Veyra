namespace Veyra.ViewModels.Progress;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : What the person reads after a workout: what was done and what went better than before.
/// </summary>
/// <param name="Visit">The workout.</param>
/// <param name="NewBests">The exercises with a better set than on any earlier visit that is known.</param>
/// <param name="WorkoutsThisWeek">The workouts of this week, this one included.</param>
public sealed record WorkoutSummary(WorkoutVisit Visit, IReadOnlyList<ExerciseProgress> NewBests, int WorkoutsThisWeek);
