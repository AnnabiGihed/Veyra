namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : One exercise of a saved gym routine.
/// </summary>
/// <param name="Code">The identifier in the list, or <see langword="null"/> for an exercise of the person.</param>
/// <param name="Name">The name the person gave it, or <see langword="null"/> for a listed exercise.</param>
/// <param name="Measure">How it is measured.</param>
/// <param name="Sets">The planned sets.</param>
/// <param name="RestSeconds">The rest after each set in seconds, or <see langword="null"/> for none.</param>
/// <param name="ChangedAtUtc">When the sets were planned.</param>
public sealed record RoutineExercise(string? Code, string? Name, ExerciseMeasure Measure, IReadOnlyList<ExerciseSet> Sets, int? RestSeconds, DateTimeOffset ChangedAtUtc)
{
	#region Public Methods
	/// <summary>
	/// Fills in the weights of the last time. The number of sets, repetitions, times and distances stay as planned, so a
	/// workout that stopped early does not shorten the routine. Weights planned after the last time win. A set done without
	/// a weight keeps the planned one.
	/// </summary>
	/// <param name="last">The last time of this exercise, or <see langword="null"/>.</param>
	/// <returns>The sets to start with.</returns>
	public IReadOnlyList<ExerciseSet> SetsAfter(LastExerciseView? last) =>
		last is { Exercise.Sets: { Count: > 0 } done } && last.StartedAtUtc > ChangedAtUtc && CanMatch(done)
			? [.. Sets.Select((set, index) => set with { WeightKg = done[Math.Min(index, done.Count - 1)].WeightKg ?? set.WeightKg })]
			: Sets;
	#endregion

	#region Private Helpers
	/// <summary>
	/// Tells whether the sets done can be matched with the planned ones. Only finished sets are kept, so after a skipped set
	/// it is unknown which ones they were. That does not matter when every planned set has the same weight.
	/// </summary>
	/// <param name="done">The sets done the last time.</param>
	/// <returns><see langword="true"/> when the weights can be taken over.</returns>
	private bool CanMatch(IReadOnlyList<ExerciseSet> done) =>
		done.Count >= Sets.Count || Sets.All(set => set.WeightKg == Sets[0].WeightKg);
	#endregion
}
