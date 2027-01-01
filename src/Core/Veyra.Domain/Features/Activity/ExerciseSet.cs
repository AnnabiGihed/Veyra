namespace Veyra.Domain.Features.Activity;

using System.Text.Json.Serialization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : One set of an exercise. Which values it holds depends on the measure of the exercise.
/// </summary>
/// <param name="Reps">The repetitions.</param>
/// <param name="WeightKg">The weight in kilograms.</param>
/// <param name="Seconds">The duration in seconds.</param>
/// <param name="DistanceMeters">The distance in metres.</param>
public sealed record ExerciseSet(
	[property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? Reps = null,
	[property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] decimal? WeightKg = null,
	[property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? Seconds = null,
	[property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? DistanceMeters = null)
{
	#region Constants
	/// <summary>
	/// The most repetitions in one set.
	/// </summary>
	public const int MaximumReps = 1000;

	/// <summary>
	/// The heaviest weight in kilograms.
	/// </summary>
	public const decimal MaximumWeightKg = 1000;

	/// <summary>
	/// The longest set in seconds, which is the longest session.
	/// </summary>
	public const int MaximumSeconds = ActivityPlan.MaximumMinutes * 60;

	/// <summary>
	/// The longest distance in metres.
	/// </summary>
	public const int MaximumDistanceMeters = 200_000;
	#endregion

	#region Public Methods
	/// <summary>
	/// Tells whether the set holds what the measure asks for, within the limits, and nothing else.
	/// </summary>
	/// <param name="measure">The measure of the exercise.</param>
	/// <returns>Whether the set can be stored.</returns>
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
	/// Tells whether every value that is present is possible.
	/// </summary>
	/// <returns>Whether nothing is out of range.</returns>
	private bool IsWithinLimits() =>
		Reps is null or (>= 1 and <= MaximumReps)
		&& WeightKg is null or (>= 0 and <= MaximumWeightKg)
		&& Seconds is null or (>= 1 and <= MaximumSeconds)
		&& DistanceMeters is null or (>= 1 and <= MaximumDistanceMeters);
	#endregion
}
