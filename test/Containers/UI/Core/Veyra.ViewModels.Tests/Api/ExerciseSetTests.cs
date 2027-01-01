namespace Veyra.ViewModels.Tests.Api;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Checks that the phone refuses the same sets as the server, because a later refusal cannot be corrected.
/// </summary>
public sealed class ExerciseSetTests
{
	#region Tests
	/// <summary>
	/// Only the values of the measure, within the limits, are accepted.
	/// </summary>
	/// <param name="measure">How the exercise is measured.</param>
	/// <param name="reps">The repetitions.</param>
	/// <param name="weight">The weight in kilograms.</param>
	/// <param name="seconds">The time.</param>
	/// <param name="meters">The distance.</param>
	/// <param name="isAccepted">The expected answer.</param>
	[Theory]
	[InlineData(ExerciseMeasure.WeightAndReps, 10, 40, null, null, true)]
	[InlineData(ExerciseMeasure.WeightAndReps, 10, null, null, null, false)]
	[InlineData(ExerciseMeasure.WeightAndReps, 1001, 40, null, null, false)]
	[InlineData(ExerciseMeasure.WeightAndReps, 10, 40, 30, null, false)]
	[InlineData(ExerciseMeasure.Reps, 12, null, null, null, true)]
	[InlineData(ExerciseMeasure.Reps, 12, 5, null, null, true)]
	[InlineData(ExerciseMeasure.Reps, null, 5, null, null, false)]
	[InlineData(ExerciseMeasure.Time, null, null, 30, null, true)]
	[InlineData(ExerciseMeasure.Time, null, null, 18001, null, false)]
	[InlineData(ExerciseMeasure.DistanceAndTime, null, null, 600, null, true)]
	[InlineData(ExerciseMeasure.DistanceAndTime, null, null, null, 5000, true)]
	[InlineData(ExerciseMeasure.DistanceAndTime, null, null, null, null, false)]
	[InlineData(ExerciseMeasure.DistanceAndTime, null, 10, 600, 5000, false)]
	[InlineData(ExerciseMeasure.WeightAndDistance, null, 20, null, 30, true)]
	[InlineData(ExerciseMeasure.WeightAndDistance, null, 20, null, null, false)]
	[InlineData((ExerciseMeasure)(-1), 10, 40, null, null, false)]
	public void Fits_Values_FollowsServer(ExerciseMeasure measure, int? reps, int? weight, int? seconds, int? meters, bool isAccepted) =>
		Assert.Equal(isAccepted, new ExerciseSet(reps, weight, seconds, meters).Fits(measure));
	#endregion
}
