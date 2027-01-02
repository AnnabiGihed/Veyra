namespace Veyra.ViewModels.Progress;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : The visits to the gym that are known, and the progress they show.
/// </summary>
public sealed class WorkoutLog
{
	#region Constants
	/// <summary>
	/// The days of a week.
	/// </summary>
	private const int DaysPerWeek = 7;

	/// <summary>
	/// The share of exercises that a workout and a routine must have in common before the workout counts as that routine.
	/// The server does not store which routine was done, and people skip or add an exercise.
	/// </summary>
	private const double LeastLikeness = 0.5;
	#endregion

	#region Static Instances
	/// <summary>
	/// A log without visits.
	/// </summary>
	public static readonly WorkoutLog Empty = new([]);
	#endregion

	#region Properties
	/// <summary>
	/// Gets the visits, newest first.
	/// </summary>
	public IReadOnlyList<WorkoutVisit> Visits { get; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="WorkoutLog"/> class. A workout whose answer got lost is both waiting and
	/// stored, so visits with the same start are one.
	/// </summary>
	/// <param name="visits">The visits, in any order.</param>
	public WorkoutLog(IEnumerable<WorkoutVisit> visits) =>
		Visits = [.. visits.DistinctBy(visit => visit.StartedAtUtc).OrderByDescending(visit => visit.StartedAtUtc)];
	#endregion

	#region Periods
	/// <summary>
	/// Finds the Monday of a week.
	/// </summary>
	/// <param name="date">A day of the week.</param>
	/// <returns>The first day of that week.</returns>
	public static DateOnly FindMonday(DateOnly date) => date.AddDays(-(((int)date.DayOfWeek + DaysPerWeek - 1) % DaysPerWeek));

	/// <summary>
	/// Lists the last weeks or months, also those without a visit.
	/// </summary>
	/// <param name="span">The length of a period.</param>
	/// <param name="today">The current date, which lies in the last period.</param>
	/// <param name="count">The number of periods.</param>
	/// <returns>The periods, oldest first.</returns>
	public IReadOnlyList<ProgressPeriod> ListPeriods(ProgressSpan span, DateOnly today, int count) =>
		[.. Enumerable.Range(1 - count, count).Select(offset => FindPeriod(span, today, offset))];

	/// <summary>
	/// Counts the weeks in a row with a visit. The current week counts once it has one, and does not break the row before.
	/// </summary>
	/// <param name="today">The current date.</param>
	/// <returns>The number of weeks.</returns>
	public int CountWeeksInRow(DateOnly today)
	{
		var weeks = Visits.Select(visit => FindMonday(visit.Date)).ToHashSet();
		var week = FindMonday(today);
		if (!weeks.Contains(week))
		{
			week = week.AddDays(-DaysPerWeek);
		}

		var count = 0;
		for (; weeks.Contains(week); week = week.AddDays(-DaysPerWeek))
		{
			count++;
		}

		return count;
	}
	#endregion

	#region Exercises
	/// <summary>
	/// Follows each exercise from visit to visit. Exercises with a measure of a newer app are left out.
	/// </summary>
	/// <returns>The exercises, the last one done first.</returns>
	public IReadOnlyList<ExerciseProgress> ListExercises() =>
	[
		.. Visits
			.SelectMany(visit => visit.Exercises.Where(exercise => exercise.Sets.Count > 0 && Enum.IsDefined(exercise.Measure)), (visit, exercise) => (Visit: visit, Exercise: exercise))
			.GroupBy(item => ExerciseKey.Of(item.Exercise))
			.Select(group => new ExerciseProgress(
				group.Key,
				group.First().Exercise.Name,
				[.. group.GroupBy(item => item.Visit).Select(visit => TimeOf(group.Key, visit.Key, [.. visit.SelectMany(item => item.Exercise.Sets)])).Reverse()])),
	];

	/// <summary>
	/// Compares a workout with the visits before it. An exercise that was never done before is no new best.
	/// The workout counts for this week even when the log was read before it was saved.
	/// </summary>
	/// <param name="visit">The workout.</param>
	/// <param name="today">The current date.</param>
	/// <returns>The summary.</returns>
	public WorkoutSummary Summarize(WorkoutVisit visit, DateOnly today)
	{
		ArgumentNullException.ThrowIfNull(visit);
		var until = new WorkoutLog(Visits.Where(other => other.StartedAtUtc < visit.StartedAtUtc).Append(visit));
		var bests = until.ListExercises().Where(exercise => exercise.Times.Count > 1 && exercise.Last.Visit == visit && exercise.Best == exercise.Last);
		return new WorkoutSummary(visit, [.. bests], new WorkoutLog(Visits.Append(visit)).FindPeriod(ProgressSpan.Week, today, 0).Visits.Count);
	}
	#endregion

	#region Routines
	/// <summary>
	/// Tells when each routine was last done. A workout counts for the routine whose exercises it resembles most.
	/// </summary>
	/// <param name="routines">The routines.</param>
	/// <returns>The last date of each routine that was done.</returns>
	public IReadOnlyDictionary<Guid, DateOnly> FindLastDates(IReadOnlyList<GymRoutineView> routines)
	{
		ArgumentNullException.ThrowIfNull(routines);
		if (routines.Count == 0)
		{
			return new Dictionary<Guid, DateOnly>();
		}

		var planned = routines.Select(routine => (routine.Id, Keys: routine.Exercises.Select(ExerciseKey.Of).ToHashSet())).ToList();
		var dates = new Dictionary<Guid, DateOnly>();
		foreach (var visit in Visits)
		{
			var done = visit.Exercises.Select(ExerciseKey.Of).ToHashSet();
			var closest = planned.Select(routine => (routine.Id, Likeness: LikenessOf(routine.Keys, done))).MaxBy(routine => routine.Likeness);
			if (closest.Likeness >= LeastLikeness)
			{
				dates.TryAdd(closest.Id, visit.Date);
			}
		}

		return dates;
	}

	/// <summary>
	/// Finds the routine whose turn it is: the one that was not done for the longest time.
	/// </summary>
	/// <param name="routines">The routines.</param>
	/// <returns>The routine, or <see langword="null"/> when there is none.</returns>
	public GymRoutineView? FindNext(IReadOnlyList<GymRoutineView> routines)
	{
		var dates = FindLastDates(routines);
		return routines.MinBy(routine => dates.GetValueOrDefault(routine.Id, DateOnly.MinValue));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Describes an exercise on one visit.
	/// </summary>
	/// <param name="key">The exercise.</param>
	/// <param name="visit">The visit.</param>
	/// <param name="sets">All its sets on that visit.</param>
	/// <returns>The time.</returns>
	private static ExerciseTime TimeOf(ExerciseKey key, WorkoutVisit visit, IReadOnlyList<ExerciseSet> sets) =>
		new(visit, sets, SetRanking.FindBest(key.Measure, sets));

	/// <summary>
	/// Calculates how much two lists of exercises have in common.
	/// </summary>
	/// <param name="planned">The exercises of a routine.</param>
	/// <param name="done">The exercises of a workout.</param>
	/// <returns>The shared part of all exercises, from 0 to 1.</returns>
	private static double LikenessOf(HashSet<ExerciseKey> planned, HashSet<ExerciseKey> done)
	{
		var shared = planned.Count(done.Contains);
		return shared == 0 ? 0 : (double)shared / (planned.Count + done.Count - shared);
	}

	/// <summary>
	/// Collects the visits of a period.
	/// </summary>
	/// <param name="span">The length of the period.</param>
	/// <param name="today">The current date.</param>
	/// <param name="offset">The position from the current period; earlier ones are negative.</param>
	/// <returns>The period.</returns>
	private ProgressPeriod FindPeriod(ProgressSpan span, DateOnly today, int offset)
	{
		var (first, next) = span == ProgressSpan.Month
			? (new DateOnly(today.Year, today.Month, 1).AddMonths(offset), new DateOnly(today.Year, today.Month, 1).AddMonths(offset + 1))
			: (FindMonday(today).AddDays(offset * DaysPerWeek), FindMonday(today).AddDays((offset + 1) * DaysPerWeek));
		return new ProgressPeriod(first, next.AddDays(-1), [.. Visits.Where(visit => visit.Date >= first && visit.Date < next)]);
	}
	#endregion
}
