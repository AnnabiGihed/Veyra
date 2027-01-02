namespace Veyra.Domain.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : What a person fills in for a gym routine.
/// </summary>
/// <param name="Name">The name.</param>
/// <param name="Note">A reminder for the workout, or null.</param>
/// <param name="Exercises">The exercises, in order.</param>
public sealed record RoutineContent(string Name, string? Note, IReadOnlyList<PlannedExercise> Exercises);
