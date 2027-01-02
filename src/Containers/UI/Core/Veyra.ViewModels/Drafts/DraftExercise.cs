namespace Veyra.ViewModels.Drafts;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : An exercise of the running workout with the sets that are planned and done.
/// </summary>
/// <param name="Code">The identifier in the list, or <see langword="null"/> for an exercise of the person.</param>
/// <param name="Name">The name the person gave it, or <see langword="null"/> for a listed exercise.</param>
/// <param name="Measure">How it is measured.</param>
/// <param name="Sets">The sets, in order.</param>
public sealed record DraftExercise(string? Code, string? Name, ExerciseMeasure Measure, IReadOnlyList<DraftSet> Sets)
{
	#region Constants
	/// <summary>
	/// The most sets the server accepts for one exercise.
	/// </summary>
	public const int MaximumSets = 50;

	/// <summary>
	/// The sets of a strength exercise done for the first time.
	/// </summary>
	private const int UsualSets = 3;

	/// <summary>
	/// The repetitions of a set done for the first time.
	/// </summary>
	private const int UsualReps = 10;

	/// <summary>
	/// The weight in kilograms of a set done for the first time.
	/// </summary>
	private const int UsualWeightKg = 10;

	/// <summary>
	/// The seconds of a hold done for the first time.
	/// </summary>
	private const int UsualHoldSeconds = 30;

	/// <summary>
	/// The seconds of a cardio exercise done for the first time: ten minutes.
	/// </summary>
	private const int UsualCardioSeconds = 600;

	/// <summary>
	/// The metres of a carry done for the first time.
	/// </summary>
	private const int UsualCarryMeters = 20;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the rest after each set in seconds, or <see langword="null"/> for none.
	/// </summary>
	public int? RestSeconds { get; init; }
	#endregion

	#region Factory Methods
	/// <summary>
	/// Prepares an exercise with the sets of the last time, or with usual sets when there was none.
	/// </summary>
	/// <param name="code">The identifier in the list, or <see langword="null"/>.</param>
	/// <param name="name">The name the person gave it, or <see langword="null"/>.</param>
	/// <param name="measure">How it is measured.</param>
	/// <param name="area">The part of the body it trains, or <see langword="null"/> when that is not known.</param>
	/// <param name="lastSets">The sets of the last time, or <see langword="null"/>.</param>
	/// <returns>The exercise with no set done.</returns>
	public static DraftExercise Create(string? code, string? name, ExerciseMeasure measure, BodyArea? area, IReadOnlyList<ExerciseSet>? lastSets) =>
		new(code, name, measure, [.. (lastSets is { Count: > 0 } ? lastSets : UsualSetsOf(measure, area)).Select(values => new DraftSet(values, false))]);
	#endregion

	#region Public Methods
	/// <summary>
	/// Changes a set, and the equal ones after it that are not done, because most people change the weight for all.
	/// </summary>
	/// <param name="index">The position of the set.</param>
	/// <param name="values">The new values.</param>
	/// <returns>The changed exercise.</returns>
	public DraftExercise ChangeSet(int index, ExerciseSet values)
	{
		var before = Sets[index].Values;
		return this with
		{
			Sets = [.. Sets.Select((set, position) => position == index || (position > index && !set.IsDone && set.Values == before) ? set with { Values = values } : set)],
		};
	}

	/// <summary>
	/// Ticks or unticks a set.
	/// </summary>
	/// <param name="index">The position of the set.</param>
	/// <param name="isDone">Whether it was done.</param>
	/// <returns>The changed exercise.</returns>
	public DraftExercise MarkSet(int index, bool isDone) =>
		this with { Sets = [.. Sets.Select((set, position) => position == index ? set with { IsDone = isDone } : set)] };

	/// <summary>
	/// Ticks every set.
	/// </summary>
	/// <returns>The changed exercise.</returns>
	public DraftExercise MarkAll() => this with { Sets = [.. Sets.Select(set => set with { IsDone = true })] };

	/// <summary>
	/// Adds a set equal to the last one.
	/// </summary>
	/// <returns>The changed exercise, or the same one at the limit.</returns>
	public DraftExercise AddSet() => Sets.Count is 0 or >= MaximumSets ? this : this with { Sets = [.. Sets, Sets[^1] with { IsDone = false }] };

	/// <summary>
	/// Removes a set.
	/// </summary>
	/// <param name="index">The position of the set.</param>
	/// <returns>The changed exercise.</returns>
	public DraftExercise RemoveSet(int index) => this with { Sets = [.. Sets.Where((_, position) => position != index)] };

	/// <summary>
	/// Takes the sets as a plan, ticked or not, as far as a routine has room for them.
	/// </summary>
	/// <returns>The exercise for a routine.</returns>
	public PlannedExercise ToPlanned() => new(Code, Name, Measure, [.. Sets.Take(PlannedExercise.MaximumSets).Select(set => set.Values)], RestSeconds);

	/// <summary>
	/// Keeps what was done.
	/// </summary>
	/// <returns>The exercise with its ticked sets, which can be none.</returns>
	public DoneExercise ToDone() => new(Code, Name, Measure, [.. Sets.Where(set => set.IsDone).Select(set => set.Values)]);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Gives the sets to start from when the exercise was never done.
	/// </summary>
	/// <param name="measure">How the exercise is measured.</param>
	/// <param name="area">The part of the body it trains; cardio lasts minutes where a hold lasts seconds.</param>
	/// <returns>The sets.</returns>
	private static IEnumerable<ExerciseSet> UsualSetsOf(ExerciseMeasure measure, BodyArea? area) => measure switch
	{
		ExerciseMeasure.Reps => Enumerable.Repeat(new ExerciseSet(Reps: UsualReps), UsualSets),
		ExerciseMeasure.Time when area == BodyArea.Cardio => [new ExerciseSet(Seconds: UsualCardioSeconds)],
		ExerciseMeasure.Time => Enumerable.Repeat(new ExerciseSet(Seconds: UsualHoldSeconds), UsualSets),
		ExerciseMeasure.DistanceAndTime => [new ExerciseSet(Seconds: UsualCardioSeconds)],
		ExerciseMeasure.WeightAndDistance => Enumerable.Repeat(new ExerciseSet(WeightKg: UsualWeightKg, DistanceMeters: UsualCarryMeters), UsualSets),
		_ => Enumerable.Repeat(new ExerciseSet(Reps: UsualReps, WeightKg: UsualWeightKg), UsualSets),
	};
	#endregion
}
