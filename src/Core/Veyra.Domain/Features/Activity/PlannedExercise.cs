namespace Veyra.Domain.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : One exercise of a gym routine as the person plans it: the sets to do and the rest between them.
/// </summary>
/// <param name="Code">The stable code in the exercise list, or null for an own exercise.</param>
/// <param name="Name">The name the person gave, or null for an exercise from the list.</param>
/// <param name="Measure">What its sets count.</param>
/// <param name="Sets">The planned sets, in order.</param>
/// <param name="RestSeconds">The rest after each set in seconds, or null for none.</param>
public sealed record PlannedExercise(string? Code, string? Name, ExerciseMeasure Measure, IReadOnlyList<ExerciseSet> Sets, int? RestSeconds)
{
	#region Constants
	/// <summary>
	/// The most planned sets of one exercise. Fewer than a workout allows, because every phone keeps all routines.
	/// </summary>
	public const int MaximumSets = 20;

	/// <summary>
	/// The longest rest in seconds: ten minutes.
	/// </summary>
	public const int MaximumRestSeconds = 600;
	#endregion

	#region Public Methods
	/// <summary>
	/// Tells whether the exercise could also be logged, and its rest and number of sets are within the limits.
	/// </summary>
	/// <returns>Whether the exercise can be stored.</returns>
	public bool IsValid() =>
		new DoneExercise(Code, Name, Measure, Sets).IsValid()
		&& Sets.Count <= MaximumSets
		&& RestSeconds is null or (>= 1 and <= MaximumRestSeconds);
	#endregion
}
