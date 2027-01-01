namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : What the person did in the gym before.
/// </summary>
/// <param name="Exercises">The last time of each exercise.</param>
/// <param name="Sessions">The last workouts, newest first.</param>
public sealed record GymHistoryView(IReadOnlyList<LastExerciseView> Exercises, IReadOnlyList<SessionView> Sessions);
