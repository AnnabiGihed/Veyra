namespace Veyra.ViewModels.Progress;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : One visit to the gym with everything that was done.
/// </summary>
/// <param name="Date">The local date.</param>
/// <param name="StartedAtUtc">When it began, which also identifies it.</param>
/// <param name="Minutes">How long it took.</param>
/// <param name="Exercises">The exercises with their sets; empty when only the duration was logged.</param>
public sealed record WorkoutVisit(DateOnly Date, DateTimeOffset StartedAtUtc, int Minutes, IReadOnlyList<DoneExercise> Exercises)
{
	#region Properties
	/// <summary>
	/// Gets the number of sets.
	/// </summary>
	public int Sets => Exercises.Sum(exercise => exercise.Sets.Count);

	/// <summary>
	/// Gets the kilograms moved: weight times repetitions. Sets without one of them do not count.
	/// </summary>
	public decimal WeightKg => Exercises.Sum(exercise => exercise.Sets.Sum(set => (set.WeightKg ?? 0) * (set.Reps ?? 0)));
	#endregion
}
