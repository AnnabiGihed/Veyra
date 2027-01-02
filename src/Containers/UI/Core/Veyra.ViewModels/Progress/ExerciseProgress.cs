namespace Veyra.ViewModels.Progress;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : How one exercise went from visit to visit.
/// </summary>
/// <param name="Key">What identifies the exercise.</param>
/// <param name="Name">The name the person gave it, or <see langword="null"/> for a listed exercise.</param>
/// <param name="Times">The visits with this exercise, oldest first; at least one.</param>
public sealed record ExerciseProgress(ExerciseKey Key, string? Name, IReadOnlyList<ExerciseTime> Times)
{
	#region Properties
	/// <summary>
	/// Gets the visit with the best set; the first one of equals, when it was reached.
	/// </summary>
	public ExerciseTime Best => Times.MaxBy(time => SetRanking.Of(Key.Measure, time.Best)) ?? Times[0];

	/// <summary>
	/// Gets the latest visit.
	/// </summary>
	public ExerciseTime Last => Times[^1];
	#endregion

	#region Public Methods
	/// <summary>
	/// Lists one value for each of the last visits, for a chart. Without any weight or distance, the repetitions or the time
	/// take their place.
	/// </summary>
	/// <param name="count">The most visits.</param>
	/// <returns>The visits with the value of their best set, oldest first.</returns>
	public IReadOnlyList<(ExerciseTime Time, decimal Value)> ListLatest(int count)
	{
		var latest = Times.TakeLast(count).Select(time => (Time: time, Rank: SetRanking.Of(Key.Measure, time.Best))).ToList();
		var usesTie = latest.TrueForAll(item => item.Rank.Main == 0);
		return [.. latest.Select(item => (item.Time, usesTie ? item.Rank.Tie : item.Rank.Main))];
	}
	#endregion
}
