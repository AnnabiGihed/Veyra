namespace Veyra.Shared.Components;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Describes one column in the table of planned sets: which value of a set it shows and how a typed number
///               changes it. The measure of an exercise decides which columns it has.
/// </summary>
/// <param name="Class">The class of the fields in the column.</param>
/// <param name="LabelKey">The key of the name of the column.</param>
/// <param name="Read">Takes the number from a set, or <see langword="null"/> while it is not filled in.</param>
/// <param name="Write">Gives the set with the typed number.</param>
internal sealed record SetColumn(string Class, string LabelKey, Func<ExerciseSet, decimal?> Read, Func<ExerciseSet, decimal?, ExerciseSet> Write)
{
	#region Constants
	/// <summary>
	/// The highest number taken over. It lies above every limit of a set, so a larger one is still refused when saving, and
	/// its metres fit in a whole number.
	/// </summary>
	private const decimal Highest = 1_000_000;
	#endregion

	#region Static Instances
	/// <summary>
	/// The repetitions.
	/// </summary>
	private static readonly SetColumn Reps = new("vy-reps", "Gym.Reps", set => set.Reps, (set, value) => set with { Reps = Whole(value) });

	/// <summary>
	/// The weight that is lifted.
	/// </summary>
	private static readonly SetColumn Weight = new("vy-weight", "Gym.Weight", set => set.WeightKg, (set, value) => set with { WeightKg = value });

	/// <summary>
	/// The weight on top of the body, where zero means none.
	/// </summary>
	private static readonly SetColumn ExtraWeight = new("vy-weight", "Gym.ExtraWeight", set => set.WeightKg, (set, value) => set with { WeightKg = value is 0 ? null : value });

	/// <summary>
	/// The whole minutes of a hold.
	/// </summary>
	private static readonly SetColumn Minutes = new(
		"vy-minutes",
		"Gym.Minutes",
		set => set.Seconds / SetText.SecondsPerMinute,
		(set, value) => WithTime(set, value, set.Seconds % SetText.SecondsPerMinute));

	/// <summary>
	/// The seconds of a hold next to its minutes.
	/// </summary>
	private static readonly SetColumn Seconds = new(
		"vy-seconds",
		"Gym.Seconds",
		set => set.Seconds % SetText.SecondsPerMinute,
		(set, value) => WithTime(set, set.Seconds / SetText.SecondsPerMinute, value));

	/// <summary>
	/// The time of a cardio exercise, which can have a part of a minute.
	/// </summary>
	private static readonly SetColumn Duration = new(
		"vy-minutes",
		"Gym.Minutes",
		set => set.Seconds / (decimal)SetText.SecondsPerMinute,
		(set, value) => WithTime(set, value, null));

	/// <summary>
	/// The distance of a cardio exercise.
	/// </summary>
	private static readonly SetColumn Kilometers = new(
		"vy-kilometers",
		"Gym.Distance",
		set => set.DistanceMeters / (decimal)SetText.MetersPerKilometer,
		(set, value) => set with { DistanceMeters = Whole(Math.Min(value ?? 0, Highest) * SetText.MetersPerKilometer) is > 0 and var meters ? meters : null });

	/// <summary>
	/// The distance of a carry.
	/// </summary>
	private static readonly SetColumn Meters = new("vy-meters", "Gym.DistanceMeters", set => set.DistanceMeters, (set, value) => set with { DistanceMeters = Whole(value) });
	#endregion

	#region Factory Methods
	/// <summary>
	/// Lists the columns of an exercise.
	/// </summary>
	/// <param name="measure">How the exercise is measured.</param>
	/// <returns>The columns from left to right.</returns>
	public static IReadOnlyList<SetColumn> Of(ExerciseMeasure measure) => measure switch
	{
		ExerciseMeasure.Reps => [Reps, ExtraWeight],
		ExerciseMeasure.Time => [Minutes, Seconds, ExtraWeight],
		ExerciseMeasure.DistanceAndTime => [Duration, Kilometers],
		ExerciseMeasure.WeightAndDistance => [Weight, Meters],
		_ => [Weight, Reps],
	};
	#endregion

	#region Private Helpers
	/// <summary>
	/// Gives the set with a time that is typed in parts. No time at all leaves it empty.
	/// </summary>
	/// <param name="set">The set.</param>
	/// <param name="minutes">The minutes, or <see langword="null"/>.</param>
	/// <param name="seconds">The seconds, or <see langword="null"/>.</param>
	/// <returns>The changed set.</returns>
	private static ExerciseSet WithTime(ExerciseSet set, decimal? minutes, decimal? seconds)
	{
		var total = Whole((Math.Min(minutes ?? 0, Highest) * SetText.SecondsPerMinute) + Math.Min(seconds ?? 0, Highest));
		return set with { Seconds = total is 0 ? null : total };
	}

	/// <summary>
	/// Rounds a typed number, because these values are counted in whole units.
	/// </summary>
	/// <param name="value">The number, or <see langword="null"/>.</param>
	/// <returns>The whole number, or <see langword="null"/>.</returns>
	private static int? Whole(decimal? value) =>
		value is { } number ? (int)Math.Round(Math.Min(number, Highest * SetText.MetersPerKilometer), MidpointRounding.AwayFromZero) : null;
	#endregion
}
