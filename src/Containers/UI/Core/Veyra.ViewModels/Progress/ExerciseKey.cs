namespace Veyra.ViewModels.Progress;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Recognises the same exercise in workouts and routines. An own exercise has no code, so its name identifies
///               it, whatever its capitals.
/// </summary>
/// <param name="Code">The identifier in the list, or <see langword="null"/> for an exercise of the person.</param>
/// <param name="Name">The name of an own exercise in capitals, or <see langword="null"/> for a listed one.</param>
/// <param name="Measure">How it is measured; other measures cannot be compared.</param>
public readonly record struct ExerciseKey(string? Code, string? Name, ExerciseMeasure Measure)
{
	#region Factory Methods
	/// <summary>
	/// Identifies an exercise that was done.
	/// </summary>
	/// <param name="exercise">The exercise.</param>
	/// <returns>The key.</returns>
	public static ExerciseKey Of(DoneExercise exercise)
	{
		ArgumentNullException.ThrowIfNull(exercise);
		return new(exercise.Code, exercise.Name?.ToUpperInvariant(), exercise.Measure);
	}

	/// <summary>
	/// Identifies an exercise of a routine.
	/// </summary>
	/// <param name="exercise">The exercise.</param>
	/// <returns>The key.</returns>
	public static ExerciseKey Of(RoutineExercise exercise)
	{
		ArgumentNullException.ThrowIfNull(exercise);
		return new(exercise.Code, exercise.Name?.ToUpperInvariant(), exercise.Measure);
	}
	#endregion
}
