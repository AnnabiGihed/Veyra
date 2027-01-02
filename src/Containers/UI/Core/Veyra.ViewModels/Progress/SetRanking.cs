namespace Veyra.ViewModels.Progress;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Ranks the sets of an exercise, to find the best one and to see progress.
/// </summary>
public static class SetRanking
{
	#region Public Methods
	/// <summary>
	/// Values a set. The heaviest, longest or furthest set wins; the second value decides between equals. Over the same
	/// distance the shortest time wins.
	/// </summary>
	/// <param name="measure">How the exercise is measured.</param>
	/// <param name="set">The set.</param>
	/// <returns>The value that counts first and the one that decides between equals.</returns>
	public static (decimal Main, decimal Tie) Of(ExerciseMeasure measure, ExerciseSet set)
	{
		ArgumentNullException.ThrowIfNull(set);
		return measure switch
		{
			ExerciseMeasure.Reps => (set.Reps ?? 0, set.WeightKg ?? 0),
			ExerciseMeasure.Time => (set.Seconds ?? 0, set.WeightKg ?? 0),
			ExerciseMeasure.DistanceAndTime => set.DistanceMeters is { } meters ? (meters, -(set.Seconds ?? int.MaxValue)) : (0, set.Seconds ?? 0),
			ExerciseMeasure.WeightAndDistance => (set.WeightKg ?? 0, set.DistanceMeters ?? 0),
			_ => (set.WeightKg ?? 0, set.Reps ?? 0),
		};
	}

	/// <summary>
	/// Finds the best set.
	/// </summary>
	/// <param name="measure">How the exercise is measured.</param>
	/// <param name="sets">The sets, at least one.</param>
	/// <returns>The best set; the first of equal ones.</returns>
	public static ExerciseSet FindBest(ExerciseMeasure measure, IEnumerable<ExerciseSet> sets) => sets.OrderByDescending(set => Of(measure, set)).First();
	#endregion
}
