namespace Veyra.Application.Features.Activity.GetGymHistory;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : What the person did in the gym lately, to repeat it or go on from it.
/// </summary>
/// <param name="Exercises">Each exercise done in the last 180 days as it was last done, the most recent first.</param>
/// <param name="Sessions">The last sessions with exercises, the most recent first.</param>
public sealed record GymHistoryView(IReadOnlyList<LastExerciseView> Exercises, IReadOnlyList<SessionView> Sessions);
