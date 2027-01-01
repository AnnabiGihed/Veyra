namespace Veyra.Domain.Tests.Features.Activity;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Activity;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Verifies which exercises a session can hold.
/// </summary>
public sealed class GymSessionTests
{
	#region Static Instances
	/// <summary>
	/// A moment after every session of these tests.
	/// </summary>
	private static readonly DateTimeOffset Now = new(2027, 1, 5, 12, 0, 0, TimeSpan.Zero);

	/// <summary>
	/// A set of ten repetitions with sixty kilograms.
	/// </summary>
	private static readonly ExerciseSet Lift = new(Reps: 10, WeightKg: 60);
	#endregion

	#region Set Tests
	/// <summary>
	/// Verifies that a set holds exactly the values its measure asks for.
	/// </summary>
	/// <param name="measure">The measure of the exercise.</param>
	/// <param name="reps">The repetitions.</param>
	/// <param name="weight">The weight in kilograms.</param>
	/// <param name="seconds">The duration in seconds.</param>
	/// <param name="distance">The distance in metres.</param>
	/// <param name="isExpected">Whether the set fits.</param>
	[Theory]
	[InlineData(ExerciseMeasure.WeightAndReps, 10, 60, null, null, true)]
	[InlineData(ExerciseMeasure.WeightAndReps, 10, 0, null, null, true)]
	[InlineData(ExerciseMeasure.WeightAndReps, 10, null, null, null, false)]
	[InlineData(ExerciseMeasure.WeightAndReps, 10, 60, 30, null, false)]
	[InlineData(ExerciseMeasure.WeightAndReps, 0, 60, null, null, false)]
	[InlineData(ExerciseMeasure.WeightAndReps, 10, 1001, null, null, false)]
	[InlineData(ExerciseMeasure.Reps, 12, null, null, null, true)]
	[InlineData(ExerciseMeasure.Reps, 12, 10, null, null, true)]
	[InlineData(ExerciseMeasure.Reps, null, 10, null, null, false)]
	[InlineData(ExerciseMeasure.Time, null, null, 45, null, true)]
	[InlineData(ExerciseMeasure.Time, null, null, null, null, false)]
	[InlineData(ExerciseMeasure.DistanceAndTime, null, null, 1200, 5000, true)]
	[InlineData(ExerciseMeasure.DistanceAndTime, null, null, null, 5000, true)]
	[InlineData(ExerciseMeasure.DistanceAndTime, null, null, 1200, null, true)]
	[InlineData(ExerciseMeasure.DistanceAndTime, null, null, null, null, false)]
	[InlineData(ExerciseMeasure.WeightAndDistance, null, 40, null, 30, true)]
	[InlineData(ExerciseMeasure.WeightAndDistance, null, 40, null, null, false)]
	[InlineData((ExerciseMeasure)99, 10, 60, null, null, false)]
	public void Fits_ValuesOfASet_FollowTheMeasure(ExerciseMeasure measure, int? reps, int? weight, int? seconds, int? distance, bool isExpected) =>
		Assert.Equal(isExpected, new ExerciseSet(reps, weight, seconds, distance).Fits(measure));
	#endregion

	#region Session Tests
	/// <summary>
	/// Verifies that a strength session keeps its exercises in order.
	/// </summary>
	[Fact]
	public void Create_ListedAndOwnExercise_AreKept()
	{
		DoneExercise[] exercises = [new("bench-press", null, ExerciseMeasure.WeightAndReps, [Lift, Lift]), new(null, "Rope pull", ExerciseMeasure.Time, [new(Seconds: 30)])];

		var session = ActivitySession.Create(AccountId.New(), Entry(exercises), null, Now);

		Assert.True(session.IsSuccess);
		Assert.Equal(exercises, session.Value.Exercises);
	}

	/// <summary>
	/// Verifies that exercises without a single way to identify them, or without sets, are refused.
	/// </summary>
	/// <param name="code">The code in the list.</param>
	/// <param name="name">The own name.</param>
	/// <param name="sets">The number of sets.</param>
	[Theory]
	[InlineData(null, null, 1)]
	[InlineData("bench-press", "Bench press", 1)]
	[InlineData("bench-press", null, 0)]
	[InlineData("bench-press", null, DoneExercise.MaximumSets + 1)]
	public void Create_ExerciseThatCannotBeStored_Fails(string? code, string? name, int sets)
	{
		var exercise = new DoneExercise(code, name, ExerciseMeasure.WeightAndReps, [.. Enumerable.Repeat(Lift, sets)]);

		var session = ActivitySession.Create(AccountId.New(), Entry([exercise]), null, Now);

		Assert.Equal(ActivityErrors.ExercisesInvalid, session.Error);
	}

	/// <summary>
	/// Verifies that only strength training typed in by hand holds exercises, and not too many.
	/// </summary>
	[Fact]
	public void Create_OtherKindImportOrTooMany_Fails()
	{
		var exercise = new DoneExercise("bench-press", null, ExerciseMeasure.WeightAndReps, [Lift]);
		SessionEntry[] refused =
		[
			Entry([exercise]) with { Kind = ActivityKind.Walk },
			Entry([exercise]) with { Source = MeasurementSource.HealthConnect, SourceId = "watch-1" },
			Entry([.. Enumerable.Repeat(exercise, ActivitySession.MaximumExercises + 1)]),
		];

		Assert.All(refused, entry => Assert.Equal(ActivityErrors.ExercisesInvalid, ActivitySession.Create(AccountId.New(), entry, null, Now).Error));
	}

	/// <summary>
	/// Verifies that an activity without exercises keeps an empty list.
	/// </summary>
	[Fact]
	public void Create_NoExercises_IsEmpty() =>
		Assert.Empty(ActivitySession.Create(AccountId.New(), Entry(null), null, Now).Value.Exercises);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds an hour of strength training.
	/// </summary>
	/// <param name="exercises">The exercises.</param>
	/// <returns>The entry.</returns>
	private static SessionEntry Entry(IReadOnlyList<DoneExercise>? exercises) =>
		new(new DateOnly(2027, 1, 5), ActivityKind.Strength, 60, Now.AddHours(-1), MeasurementSource.Manual, null, null, exercises);
	#endregion
}
