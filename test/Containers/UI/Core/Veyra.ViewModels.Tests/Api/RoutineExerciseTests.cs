namespace Veyra.ViewModels.Tests.Api;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Checks which weights a routine starts with: the planned ones, or those of the last time.
/// </summary>
public sealed class RoutineExerciseTests
{
	#region Static Instances
	/// <summary>
	/// When the sets of the exercise were last planned.
	/// </summary>
	private static readonly DateTimeOffset ChangedAt = new(2027, 1, 2, 9, 0, 0, TimeSpan.Zero);

	/// <summary>
	/// A plan of three sets.
	/// </summary>
	private static readonly RoutineExercise Planned =
		new("squat", null, ExerciseMeasure.WeightAndReps, [new(8, 60), new(8, 60), new(8, 60)], 90, ChangedAt);
	#endregion

	#region Tests
	/// <summary>
	/// The weights of a later workout come back set by set, and the last one fills in for sets that were not done.
	/// </summary>
	[Fact]
	public void SetsAfter_DoneLater_TakesWeightsOnly() => Assert.Equal(
		[new ExerciseSet(8, 62.5m), new ExerciseSet(8, 65), new ExerciseSet(8, 65)],
		Planned.SetsAfter(Last(ChangedAt.AddDays(1), new(10, 62.5m), new(5, 65))));

	/// <summary>
	/// After a skipped warm-up it is unknown which sets were done, so the warm-up does not get the working weight.
	/// </summary>
	[Fact]
	public void SetsAfter_FewerSetsOfDifferentWeights_KeepsPlan()
	{
		var planned = Planned with { Sets = [new(8, 40), new(8, 80), new(8, 80)] };
		Assert.Equal(planned.Sets, planned.SetsAfter(Last(ChangedAt.AddDays(1), new(8, 80), new(8, 80))));
	}

	/// <summary>
	/// A plan the person changed after the last workout is kept as it is.
	/// </summary>
	[Fact]
	public void SetsAfter_RoutineChangedSince_KeepsPlan() =>
		Assert.Equal(Planned.Sets, Planned.SetsAfter(Last(ChangedAt.AddDays(-1), new ExerciseSet(10, 80))));

	/// <summary>
	/// An earlier server does not say when the last time was, and then the plan is kept.
	/// </summary>
	[Fact]
	public void SetsAfter_TimeUnknown_KeepsPlan() => Assert.Equal(Planned.Sets, Planned.SetsAfter(Last(null, new ExerciseSet(10, 80))));

	/// <summary>
	/// An exercise that was never done, or done without weight, keeps the planned weight.
	/// </summary>
	[Fact]
	public void SetsAfter_NoWeightKnown_KeepsPlan()
	{
		Assert.Equal(Planned.Sets, Planned.SetsAfter(null));
		Assert.Equal(Planned.Sets, Planned.SetsAfter(Last(ChangedAt.AddDays(1), new ExerciseSet(12))));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds the last time the squat was done.
	/// </summary>
	/// <param name="startedAt">When the workout started, if known.</param>
	/// <param name="sets">The sets.</param>
	/// <returns>The last time.</returns>
	private static LastExerciseView Last(DateTimeOffset? startedAt, params ExerciseSet[] sets) =>
		new(new DateOnly(2027, 1, 3), new DoneExercise("squat", null, ExerciseMeasure.WeightAndReps, sets), startedAt);
	#endregion
}
