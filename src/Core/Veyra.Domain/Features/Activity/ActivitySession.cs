namespace Veyra.Domain.Features.Activity;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : One activity a person did.
/// </summary>
public sealed class ActivitySession : LightweightAggregateRoot<ActivitySessionId>
{
	#region Constants
	/// <summary>
	/// The most characters of the identifier a health source gives to a record.
	/// </summary>
	public const int MaximumSourceIdLength = 100;

	/// <summary>
	/// The most exercises in one session.
	/// </summary>
	public const int MaximumExercises = 40;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the owner.
	/// </summary>
	public AccountId AccountId { get; private set; } = null!; // The persistence layer sets it through the constructor or the column.

	/// <summary>
	/// Gets the local date.
	/// </summary>
	public DateOnly Date { get; private set; }

	/// <summary>
	/// Gets the kind.
	/// </summary>
	public ActivityKind Kind { get; private set; }

	/// <summary>
	/// Gets the duration.
	/// </summary>
	public int Minutes { get; private set; }

	/// <summary>
	/// Gets the start.
	/// </summary>
	public DateTimeOffset StartedAtUtc { get; private set; }

	/// <summary>
	/// Gets the estimated energy, when it could be estimated. It is never part of the intake budget.
	/// </summary>
	public int? EstimatedKcal { get; private set; }

	/// <summary>
	/// Gets where it came from.
	/// </summary>
	public MeasurementSource Source { get; private set; }

	/// <summary>
	/// Gets the identifier at the source.
	/// </summary>
	public string? SourceId { get; private set; }

	/// <summary>
	/// Gets the planned slot it fulfils.
	/// </summary>
	public Guid? PlanId { get; private set; }

	/// <summary>
	/// Gets the exercises done in the gym; empty for any other activity.
	/// </summary>
	public IReadOnlyList<DoneExercise> Exercises { get; private set; } = [];
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="ActivitySession"/> class for the persistence layer.
	/// </summary>
	private ActivitySession()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="ActivitySession"/> class.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	private ActivitySession(AccountId accountId)
		: base(ActivitySessionId.New())
	{
		AccountId = accountId;
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Records an activity.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	/// <param name="entry">What was done.</param>
	/// <param name="estimatedKcal">The estimate, if any.</param>
	/// <param name="now">The current instant.</param>
	/// <returns>The session, or a validation failure.</returns>
	public static Result<ActivitySession> Create(AccountId accountId, SessionEntry entry, int? estimatedKcal, DateTimeOffset now)
	{
		ArgumentNullException.ThrowIfNull(entry);
		var imported = entry.Source == MeasurementSource.HealthConnect;
		var allowed = entry.Minutes is >= ActivityPlan.MinimumMinutes and <= ActivityPlan.MaximumMinutes
			&& entry.StartedAtUtc <= now
			&& (!imported || entry.SourceId is { Length: > 0 and <= MaximumSourceIdLength });
		if (!allowed)
		{
			return Result.Failure<ActivitySession>(ActivityErrors.SessionInvalid);
		}

		var exercises = entry.Exercises ?? [];
		if (exercises.Count > 0 && !CanHold(entry, exercises))
		{
			return Result.Failure<ActivitySession>(ActivityErrors.ExercisesInvalid);
		}

		return new ActivitySession(accountId)
		{
			Date = entry.Date,
			Kind = entry.Kind,
			Minutes = entry.Minutes,
			StartedAtUtc = entry.StartedAtUtc.ToUniversalTime(),
			EstimatedKcal = estimatedKcal,
			Source = entry.Source,
			SourceId = imported ? entry.SourceId : null,
			PlanId = entry.PlanId?.Value,
			Exercises = [.. exercises],
			Version = 1,
		};
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Tells whether the exercises belong to a session typed in as strength training and can all be stored.
	/// </summary>
	/// <param name="entry">What was done.</param>
	/// <param name="exercises">The exercises, at least one.</param>
	/// <returns>Whether the session can hold them.</returns>
	private static bool CanHold(SessionEntry entry, IReadOnlyList<DoneExercise> exercises) =>
		entry is { Kind: ActivityKind.Strength, Source: MeasurementSource.Manual }
		&& exercises.Count <= MaximumExercises
		&& exercises.All(exercise => exercise?.IsValid() == true);
	#endregion
}
