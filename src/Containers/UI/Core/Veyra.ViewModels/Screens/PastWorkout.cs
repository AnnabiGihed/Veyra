namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : A workout the person did before and can repeat, also when it still waits to be sent.
/// </summary>
/// <param name="StartedAtUtc">When it began.</param>
/// <param name="Exercises">What was done.</param>
public sealed record PastWorkout(DateTimeOffset StartedAtUtc, IReadOnlyList<DoneExercise> Exercises);
