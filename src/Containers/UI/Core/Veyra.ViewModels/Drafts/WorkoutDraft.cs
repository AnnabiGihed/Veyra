namespace Veyra.ViewModels.Drafts;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : The gym workout that is going on. It stays on the phone until the person finishes it.
/// </summary>
/// <param name="OperationId">The identifier the finished workout is sent with.</param>
/// <param name="StartedAtUtc">When it began.</param>
/// <param name="Exercises">The exercises, in order.</param>
public sealed record WorkoutDraft(Guid OperationId, DateTimeOffset StartedAtUtc, IReadOnlyList<DraftExercise> Exercises)
{
	#region Constants
	/// <summary>
	/// The most exercises the server accepts in one workout.
	/// </summary>
	public const int MaximumExercises = 40;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the request fixed when the person finished, so that a repeat after a crash sends the same workout.
	/// </summary>
	public LogSessionRequest? Finished { get; init; }

	/// <summary>
	/// Gets when the rest after the last set is over, or <see langword="null"/> when nobody rests. It is a moment and not a
	/// countdown, so that it stays right while the screen is off.
	/// </summary>
	public DateTimeOffset? RestEndsAtUtc { get; init; }
	#endregion

	#region Public Methods
	/// <summary>
	/// Counts the whole minutes since the start.
	/// </summary>
	/// <param name="now">The current time.</param>
	/// <returns>The minutes, also for a workout that was forgotten for years.</returns>
	public int ElapsedMinutesAt(DateTimeOffset now) => (int)Math.Min((now - StartedAtUtc).TotalMinutes, int.MaxValue);

	/// <summary>
	/// Changes one exercise.
	/// </summary>
	/// <param name="index">The position of the exercise.</param>
	/// <param name="change">The change.</param>
	/// <returns>The changed workout.</returns>
	public WorkoutDraft Change(int index, Func<DraftExercise, DraftExercise> change) =>
		this with { Exercises = [.. Exercises.Select((exercise, position) => position == index ? change(exercise) : exercise)] };

	/// <summary>
	/// Removes one exercise.
	/// </summary>
	/// <param name="index">The position of the exercise.</param>
	/// <returns>The changed workout.</returns>
	public WorkoutDraft Remove(int index) => this with { Exercises = [.. Exercises.Where((_, position) => position != index)] };
	#endregion
}
