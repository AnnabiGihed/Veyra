namespace Veyra.ViewModels.Tests.Drafts;

using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Drafts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Checks how the sets of an exercise are filled in and changed during a workout.
/// </summary>
public sealed class DraftExerciseTests
{
	#region Starting Tests
	/// <summary>
	/// Every measure starts with sets the server accepts, so a tick is enough.
	/// </summary>
	/// <param name="measure">How the exercise is measured.</param>
	[Theory]
	[InlineData(ExerciseMeasure.WeightAndReps)]
	[InlineData(ExerciseMeasure.Reps)]
	[InlineData(ExerciseMeasure.Time)]
	[InlineData(ExerciseMeasure.DistanceAndTime)]
	[InlineData(ExerciseMeasure.WeightAndDistance)]
	public void Create_FirstTime_FillsInAcceptedSets(ExerciseMeasure measure)
	{
		var exercise = DraftExercise.Create("any", null, measure, null, null);
		Assert.NotEmpty(exercise.Sets);
		Assert.All(exercise.Sets, set => Assert.True(set.Values.Fits(measure)));
		Assert.Empty(exercise.ToDone().Sets);
	}

	/// <summary>
	/// Cardio starts with one set of minutes where a hold starts with seconds.
	/// </summary>
	[Fact]
	public void Create_CardioByTime_StartsWithMinutes() =>
		Assert.Equal(600, Assert.Single(DraftExercise.Create("jump-rope", null, ExerciseMeasure.Time, BodyArea.Cardio, null).Sets).Values.Seconds);

	/// <summary>
	/// The sets of the last time are filled in again.
	/// </summary>
	[Fact]
	public void Create_DoneBefore_RepeatsLastSets()
	{
		ExerciseSet[] last = [new(8, 60), new(6, 65)];
		Assert.Equal(last, DraftExercise.Create("squat", null, ExerciseMeasure.WeightAndReps, BodyArea.Legs, last).Sets.Select(set => set.Values));
	}
	#endregion

	#region Changing Tests
	/// <summary>
	/// A changed weight goes on to the equal sets after it, and not to done or different ones.
	/// </summary>
	[Fact]
	public void ChangeSet_EqualSetsAfterIt_ChangeToo()
	{
		var exercise = DraftExercise.Create("squat", null, ExerciseMeasure.WeightAndReps, null, [new(10, 40), new(10, 40), new(10, 40), new(5, 50), new(10, 40)]).MarkSet(4, isDone: true);
		var changed = exercise.ChangeSet(1, new ExerciseSet(10, 45));
		Assert.Equal([40, 45, 45, 50, 40], changed.Sets.Select(set => (int)(set.Values.WeightKg ?? 0)));
	}

	/// <summary>
	/// Only ticked sets are kept at the end.
	/// </summary>
	[Fact]
	public void ToDone_SomeTicked_KeepsThose()
	{
		var exercise = DraftExercise.Create(null, "Own", ExerciseMeasure.Reps, null, [new(5), new(6), new(7)]).MarkSet(1, isDone: true);
		var done = exercise.ToDone();
		Assert.Equal("Own", done.Name);
		Assert.Equal(6, Assert.Single(done.Sets).Reps);
		Assert.Equal(3, exercise.MarkAll().ToDone().Sets.Count);
	}

	/// <summary>
	/// An added set equals the last one but is not done, and the number of sets has a limit.
	/// </summary>
	[Fact]
	public void AddSet_UpToLimit_RepeatsLastSet()
	{
		var exercise = DraftExercise.Create("squat", null, ExerciseMeasure.WeightAndReps, null, [new(8, 60)]).MarkAll().AddSet();
		Assert.Equal(new DraftSet(new ExerciseSet(8, 60), false), exercise.Sets[1]);
		for (var index = 0; index < DraftExercise.MaximumSets; index++)
		{
			exercise = exercise.AddSet();
		}

		Assert.Equal(DraftExercise.MaximumSets, exercise.Sets.Count);
		Assert.Equal(DraftExercise.MaximumSets - 1, exercise.RemoveSet(0).Sets.Count);
	}
	#endregion
}
