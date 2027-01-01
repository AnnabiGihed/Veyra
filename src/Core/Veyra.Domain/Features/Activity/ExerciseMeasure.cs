namespace Veyra.Domain.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : What is counted in a set of an exercise. The values are stored and may only be added to.
/// </summary>
public enum ExerciseMeasure
{
	/// <summary>
	/// A weight and the number of repetitions.
	/// </summary>
	WeightAndReps = 0,

	/// <summary>
	/// Repetitions, with an added weight when there is one.
	/// </summary>
	Reps = 1,

	/// <summary>
	/// A duration, with an added weight when there is one.
	/// </summary>
	Time = 2,

	/// <summary>
	/// A distance, a duration or both.
	/// </summary>
	DistanceAndTime = 3,

	/// <summary>
	/// A weight carried or moved over a distance.
	/// </summary>
	WeightAndDistance = 4,
}
