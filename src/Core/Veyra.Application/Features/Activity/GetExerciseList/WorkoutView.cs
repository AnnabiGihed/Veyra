namespace Veyra.Application.Features.Activity.GetExerciseList;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : A ready workout to start from.
/// </summary>
/// <param name="Code">The stable code.</param>
/// <param name="Name">The name.</param>
/// <param name="Exercises">The codes of its exercises, in order.</param>
public sealed record WorkoutView(string Code, string Name, IReadOnlyList<string> Exercises);
