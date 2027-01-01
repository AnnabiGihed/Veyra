namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : One set of a gym exercise. Only the values that the measure of the exercise asks for are filled in.
/// </summary>
/// <param name="Reps">The repetitions.</param>
/// <param name="WeightKg">The weight in kilograms.</param>
/// <param name="Seconds">The time in seconds.</param>
/// <param name="DistanceMeters">The distance in metres.</param>
public sealed record ExerciseSet(int? Reps = null, decimal? WeightKg = null, int? Seconds = null, int? DistanceMeters = null)
{
	#region Constants
	/// <summary>
	/// The most repetitions the server accepts.
	/// </summary>
	private const int MaximumReps = 1000;

	/// <summary>
	/// The highest weight in kilograms the server accepts.
	/// </summary>
	private const decimal MaximumWeightKg = 1000;

	/// <summary>
	/// The longest time in seconds the server accepts: five hours.
	/// </summary>
	private const int MaximumSeconds = 18_000;

	/// <summary>
	/// The longest distance in metres the server accepts.
	/// </summary>
	private const int MaximumDistanceMeters = 200_000;
	#endregion

	#region Public Methods
	/// <summary>
	/// Tells whether the server will accept this set for an exercise. A refusal after the workout was queued would
	/// reach the person too late to correct it.
	/// </summary>
	/// <param name="measure">How the exercise is measured.</param>
	/// <returns><see langword="true"/> when the values fit the measure and the limits.</returns>
	public bool Fits(ExerciseMeasure measure) => IsWithinLimits() && measure switch
	{
		ExerciseMeasure.WeightAndReps => this is { Reps: not null, WeightKg: not null, Seconds: null, DistanceMeters: null },
		ExerciseMeasure.Reps => this is { Reps: not null, Seconds: null, DistanceMeters: null },
		ExerciseMeasure.Time => this is { Seconds: not null, Reps: null, DistanceMeters: null },
		ExerciseMeasure.DistanceAndTime => this is { Reps: null, WeightKg: null } and not { Seconds: null, DistanceMeters: null },
		ExerciseMeasure.WeightAndDistance => this is { WeightKg: not null, DistanceMeters: not null, Reps: null, Seconds: null },
		_ => false,
	};
	#endregion

	#region Private Helpers
	/// <summary>
	/// Tells whether every filled-in value is within the limits of the server.
	/// </summary>
	/// <returns><see langword="true"/> when no value is out of range.</returns>
	private bool IsWithinLimits() =>
		Reps is null or (>= 1 and <= MaximumReps)
		&& WeightKg is null or (>= 0 and <= MaximumWeightKg)
		&& Seconds is null or (>= 1 and <= MaximumSeconds)
		&& DistanceMeters is null or (>= 1 and <= MaximumDistanceMeters);
	#endregion
}
