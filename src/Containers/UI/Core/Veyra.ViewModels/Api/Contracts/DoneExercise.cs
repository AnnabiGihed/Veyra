namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : One exercise of a gym workout with its sets. It comes from the list of the server or has a name of its own.
/// </summary>
/// <param name="Code">The identifier in the list, or <see langword="null"/> for an exercise of the person.</param>
/// <param name="Name">The name the person gave it, or <see langword="null"/> for a listed exercise.</param>
/// <param name="Measure">How it is measured.</param>
/// <param name="Sets">The sets that were done.</param>
public sealed record DoneExercise(string? Code, string? Name, ExerciseMeasure Measure, IReadOnlyList<ExerciseSet> Sets);
