namespace Veyra.Domain.Features.Activity;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Owns a gym workout the person planned to start again and again. Starting it never changes it.
/// </summary>
public sealed class GymRoutine : LightweightAggregateRoot<GymRoutineId>
{
	#region Constants
	/// <summary>
	/// The most routines of one account.
	/// </summary>
	public const int MaximumPerAccount = 30;

	/// <summary>
	/// The longest name.
	/// </summary>
	public const int MaximumNameLength = 80;

	/// <summary>
	/// The longest note.
	/// </summary>
	public const int MaximumNoteLength = 500;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the owner.
	/// </summary>
	public AccountId AccountId { get; private set; } = null!; // The persistence layer sets it through the constructor or the column.

	/// <summary>
	/// Gets the name.
	/// </summary>
	public string Name { get; private set; } = string.Empty;

	/// <summary>
	/// Gets the reminder for the workout.
	/// </summary>
	public string? Note { get; private set; }

	/// <summary>
	/// Gets the exercises, in order.
	/// </summary>
	public IReadOnlyList<RoutineExercise> Exercises { get; private set; } = [];
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="GymRoutine"/> class for the persistence layer.
	/// </summary>
	private GymRoutine()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="GymRoutine"/> class.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	private GymRoutine(AccountId accountId)
		: base(GymRoutineId.New()) => AccountId = accountId;
	#endregion

	#region Factory Methods
	/// <summary>
	/// Plans a routine.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	/// <param name="content">What the person filled in.</param>
	/// <param name="now">The current time.</param>
	/// <returns>The routine, or <c>Activity.Routine.Invalid</c>.</returns>
	public static Result<GymRoutine> Create(AccountId accountId, RoutineContent content, DateTimeOffset now)
	{
		var routine = new GymRoutine(accountId);
		var updated = routine.Update(content, now);
		return updated.IsSuccess ? routine : Result.Failure<GymRoutine>(updated.Error, updated.ResultExceptionType);
	}
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Replaces the content. An exercise whose sets stay the same keeps the time they were planned.
	/// </summary>
	/// <param name="content">What the person filled in.</param>
	/// <param name="now">The current time.</param>
	/// <returns>Success, or <c>Activity.Routine.Invalid</c>.</returns>
	public Result Update(RoutineContent content, DateTimeOffset now)
	{
		ArgumentNullException.ThrowIfNull(content);
		if (!IsAllowed(content))
		{
			return Result.Failure(ActivityErrors.RoutineInvalid);
		}

		Name = content.Name.Trim();
		Note = string.IsNullOrWhiteSpace(content.Note) ? null : content.Note.Trim();
		Exercises = [.. content.Exercises.Select(planned => Plan(planned, now))];
		Version++;
		return Result.Success();
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks the limits of a routine.
	/// </summary>
	/// <param name="content">What the person filled in.</param>
	/// <returns>Whether it can be stored.</returns>
	private static bool IsAllowed(RoutineContent content) =>
		!string.IsNullOrWhiteSpace(content.Name)
		&& content.Name.Trim().Length <= MaximumNameLength
		&& (content.Note is null || content.Note.Trim().Length <= MaximumNoteLength)
		&& content.Exercises is { Count: >= 1 and <= ActivitySession.MaximumExercises }
		&& content.Exercises.All(exercise => exercise?.IsValid() == true);

	/// <summary>
	/// Prepares an exercise for storage.
	/// </summary>
	/// <param name="planned">The planned exercise.</param>
	/// <param name="now">The current time.</param>
	/// <returns>The exercise with the time its sets were planned.</returns>
	private RoutineExercise Plan(PlannedExercise planned, DateTimeOffset now) => new(
		planned.Code,
		planned.Name,
		planned.Measure,
		planned.Sets,
		planned.RestSeconds,
		Exercises.FirstOrDefault(exercise => exercise.HasSamePlan(planned))?.ChangedAtUtc ?? now);
	#endregion
}
