namespace Veyra.ViewModels.Tests.Progress;

using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Progress;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Checks the weeks, months, bests and routines that the visits to the gym add up to.
/// </summary>
public sealed class WorkoutLogTests
{
	#region Static Instances
	/// <summary>
	/// A Tuesday; its week runs from 28 December to 3 January.
	/// </summary>
	private static readonly DateOnly Today = new(2026, 12, 29);
	#endregion

	#region Period Tests
	/// <summary>
	/// Every week has its own visits from Monday to Sunday, and a week without one is listed too.
	/// </summary>
	[Fact]
	public void ListPeriods_Weeks_SplitsOnMonday()
	{
		var log = new WorkoutLog([Visit(Today), Visit(new DateOnly(2026, 12, 28)), Visit(new DateOnly(2026, 12, 20))]);

		var weeks = log.ListPeriods(ProgressSpan.Week, Today, 3);

		Assert.Equal([1, 0, 2], weeks.Select(week => week.Visits.Count));
		Assert.Equal(new DateOnly(2026, 12, 28), weeks[^1].First);
		Assert.Equal(new DateOnly(2027, 1, 3), weeks[^1].Last);
	}

	/// <summary>
	/// Months follow the calendar over the turn of the year.
	/// </summary>
	[Fact]
	public void ListPeriods_Months_FollowCalendar()
	{
		var log = new WorkoutLog([Visit(new DateOnly(2027, 1, 1)), Visit(new DateOnly(2026, 12, 31)), Visit(new DateOnly(2026, 11, 30))]);

		var months = log.ListPeriods(ProgressSpan.Month, new DateOnly(2027, 1, 31), 3);

		Assert.Equal([1, 1, 1], months.Select(month => month.Visits.Count));
		Assert.Equal(new DateOnly(2026, 11, 1), months[0].First);
		Assert.Equal(new DateOnly(2027, 1, 31), months[^1].Last);
	}

	/// <summary>
	/// A period adds up workouts, minutes, sets and weight; sets without weight move none.
	/// </summary>
	[Fact]
	public void TotalOf_EachFigure_AddsUp()
	{
		var visit = Visit(Today, Squat(new(8, 60), new(5, 80)), new DoneExercise("plank", null, ExerciseMeasure.Time, [new(Seconds: 45)]));
		var period = new ProgressPeriod(Today, Today, [visit, Visit(Today.AddDays(-1))]);

		Assert.Equal(2, period.TotalOf(ProgressFigure.Workouts));
		Assert.Equal(90, period.TotalOf(ProgressFigure.Minutes));
		Assert.Equal(3, period.TotalOf(ProgressFigure.Sets));
		Assert.Equal(880, period.TotalOf(ProgressFigure.Weight));
	}

	/// <summary>
	/// The current week does not break the row while it has no visit yet, but a missed week does.
	/// </summary>
	[Fact]
	public void CountWeeksInRow_CurrentWeekEmpty_KeepsRow()
	{
		var log = new WorkoutLog([Visit(Today.AddDays(-7)), Visit(Today.AddDays(-14)), Visit(Today.AddDays(-28))]);

		Assert.Equal(2, log.CountWeeksInRow(Today));
		Assert.Equal(0, log.CountWeeksInRow(Today.AddDays(14)));
		Assert.Equal(0, WorkoutLog.Empty.CountWeeksInRow(Today));
	}

	/// <summary>
	/// A workout that is both waiting and stored counts once.
	/// </summary>
	[Fact]
	public void Constructor_SameStart_CountsOnce()
	{
		Assert.Single(new WorkoutLog([Visit(Today), Visit(Today)]).Visits);
	}
	#endregion

	#region Exercise Tests
	/// <summary>
	/// An exercise is followed over its visits, with the heaviest set as the best.
	/// </summary>
	[Fact]
	public void ListExercises_TwoVisits_FindsBest()
	{
		var log = new WorkoutLog([Visit(Today, Squat(new ExerciseSet(8, 60))), Visit(Today.AddDays(-7), Squat(new(10, 60), new(3, 70)))]);

		var exercise = Assert.Single(log.ListExercises());

		Assert.Equal(new ExerciseSet(3, 70), exercise.Best.Best);
		Assert.Equal(Today, exercise.Last.Visit.Date);
		Assert.Equal([70, 60], exercise.ListLatest(12).Select(item => item.Value));
	}

	/// <summary>
	/// Repetitions stand in for the weight of an exercise that was always done without one.
	/// </summary>
	[Fact]
	public void ListLatest_NoWeight_UsesRepetitions()
	{
		var log = new WorkoutLog([Visit(Today, Squat(new ExerciseSet(12))), Visit(Today.AddDays(-7), Squat(new ExerciseSet(10)))]);

		Assert.Equal([10, 12], Assert.Single(log.ListExercises()).ListLatest(12).Select(item => item.Value));
	}

	/// <summary>
	/// More weight than ever before is a new best; the same weight and the first time are not.
	/// </summary>
	[Fact]
	public void Summarize_MoreWeight_ListsNewBest()
	{
		var earlier = Visit(Today.AddDays(-1), Squat(new ExerciseSet(8, 60)));
		var better = Visit(Today, Squat(new ExerciseSet(8, 65)), new DoneExercise("plank", null, ExerciseMeasure.Time, [new(Seconds: 45)]));

		var summary = new WorkoutLog([earlier, better]).Summarize(better, Today);

		Assert.Equal("squat", Assert.Single(summary.NewBests).Key.Code);
		Assert.Equal(2, summary.WorkoutsThisWeek);
		var equal = Visit(Today, Squat(new ExerciseSet(8, 60)));
		Assert.Empty(new WorkoutLog([earlier, equal]).Summarize(equal, Today).NewBests);
	}

	/// <summary>
	/// The saved workout counts for its week also when the log was read before.
	/// </summary>
	[Fact]
	public void Summarize_NotInLog_CountsWorkout()
	{
		Assert.Equal(1, WorkoutLog.Empty.Summarize(Visit(Today), Today).WorkoutsThisWeek);
	}

	/// <summary>
	/// Each measure has its own best set; over the same distance the shorter time wins.
	/// </summary>
	/// <param name="measure">How the exercise is measured.</param>
	/// <param name="expected">The position of the best set.</param>
	[Theory]
	[InlineData(ExerciseMeasure.WeightAndReps, 1)]
	[InlineData(ExerciseMeasure.Reps, 0)]
	[InlineData(ExerciseMeasure.Time, 2)]
	[InlineData(ExerciseMeasure.DistanceAndTime, 1)]
	[InlineData(ExerciseMeasure.WeightAndDistance, 1)]
	public void FindBest_EachMeasure_RanksSets(ExerciseMeasure measure, int expected)
	{
		ExerciseSet[] sets = [new(12, 40, 300, 1000), new(8, 50, 280, 1000), new(8, 45, 600, 900)];

		Assert.Equal(sets[expected], SetRanking.FindBest(measure, sets));
	}
	#endregion

	#region Routine Tests
	/// <summary>
	/// A workout counts for the routine it resembles most, and the one not done for longest is next.
	/// </summary>
	[Fact]
	public void FindNext_OneDone_ReturnsOther()
	{
		var legs = Routine("Legs", "squat", "leg-press");
		var push = Routine("Push", "bench", "dip");
		var log = new WorkoutLog([Visit(Today, Squat(new ExerciseSet(8, 60)))]);

		Assert.Equal(Today, Assert.Single(log.FindLastDates([legs, push])).Value);
		Assert.Same(push, log.FindNext([legs, push]));
		Assert.Null(log.FindNext([]));
		Assert.Empty(log.FindLastDates([]));
	}

	/// <summary>
	/// A workout that shares too little with a routine does not count for it.
	/// </summary>
	[Fact]
	public void FindLastDates_FewShared_FindsNone()
	{
		var log = new WorkoutLog([Visit(Today, Squat(new ExerciseSet(8, 60)))]);

		Assert.Empty(log.FindLastDates([Routine("Long", "squat", "a", "b", "c")]));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds a visit of 45 minutes.
	/// </summary>
	/// <param name="date">The day.</param>
	/// <param name="exercises">What was done.</param>
	/// <returns>The visit.</returns>
	private static WorkoutVisit Visit(DateOnly date, params DoneExercise[] exercises) =>
		new(date, new DateTimeOffset(date, new TimeOnly(18, 0), TimeSpan.Zero), 45, exercises);

	/// <summary>
	/// Builds squats.
	/// </summary>
	/// <param name="sets">The sets.</param>
	/// <returns>The exercise.</returns>
	private static DoneExercise Squat(params ExerciseSet[] sets) => new("squat", null, ExerciseMeasure.WeightAndReps, sets);

	/// <summary>
	/// Builds a routine.
	/// </summary>
	/// <param name="name">The name.</param>
	/// <param name="codes">The exercises.</param>
	/// <returns>The routine.</returns>
	private static GymRoutineView Routine(string name, params string[] codes) => new(
		Guid.NewGuid(),
		name,
		null,
		[.. codes.Select(code => new RoutineExercise(code, null, ExerciseMeasure.WeightAndReps, [new(8, 60)], null, DateTimeOffset.UnixEpoch))],
		1);
	#endregion
}
