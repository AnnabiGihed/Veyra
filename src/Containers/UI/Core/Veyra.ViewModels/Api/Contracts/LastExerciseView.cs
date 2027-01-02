namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : The last time the person did an exercise, to fill in the same weights and repetitions.
/// </summary>
/// <param name="Date">The local date.</param>
/// <param name="Exercise">The exercise with its sets.</param>
/// <param name="StartedAtUtc">When that workout began, or <see langword="null"/> in a copy saved by an earlier version.</param>
public sealed record LastExerciseView(DateOnly Date, DoneExercise Exercise, DateTimeOffset? StartedAtUtc = null);
