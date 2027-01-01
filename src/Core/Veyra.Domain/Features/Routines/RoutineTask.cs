namespace Veyra.Domain.Features.Routines;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Owns one step of a person's morning or evening routine. Deleting a task archives it, so that old plans stay
///               readable.
/// </summary>
public sealed class RoutineTask : LightweightAggregateRoot<RoutineTaskId>
{
	#region Constants
	/// <summary>
	/// The longest name of a task.
	/// </summary>
	public const int MaximumNameLength = 80;

	/// <summary>
	/// The longest duration of a task in minutes.
	/// </summary>
	public const int MaximumDurationMinutes = 240;

	/// <summary>
	/// The most tasks an account keeps active.
	/// </summary>
	public const int MaximumActiveTasks = 50;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the account.
	/// </summary>
	public AccountId AccountId { get; private set; } = null!; // Set by the factory and by EF Core before any read.

	/// <summary>
	/// Gets the name.
	/// </summary>
	public string Name { get; private set; } = string.Empty;

	/// <summary>
	/// Gets the group.
	/// </summary>
	public RoutineCategory Category { get; private set; }

	/// <summary>
	/// Gets the duration in minutes.
	/// </summary>
	public int DurationMinutes { get; private set; }

	/// <summary>
	/// Gets a value indicating whether the task may never be dropped.
	/// </summary>
	public bool IsRequired { get; private set; }

	/// <summary>
	/// Gets when the task may be done.
	/// </summary>
	public RoutinePlacement Placement { get; private set; }

	/// <summary>
	/// Gets the weekdays of the plan dates on which the task applies.
	/// </summary>
	public Weekdays Days { get; private set; }

	/// <summary>
	/// Gets the task that must be done first.
	/// </summary>
	public RoutineTaskId? DependsOnId { get; private set; }

	/// <summary>
	/// Gets the place in the order the person chose, lowest first.
	/// </summary>
	public int Position { get; private set; }

	/// <summary>
	/// Gets a value indicating whether the person removed the task.
	/// </summary>
	public bool IsArchived { get; private set; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="RoutineTask"/> class for the persistence layer.
	/// </summary>
	private RoutineTask()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="RoutineTask"/> class.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="position">The place in the order.</param>
	private RoutineTask(AccountId accountId, int position)
		: base(RoutineTaskId.New())
	{
		AccountId = accountId;
		Position = position;
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Creates a task. Its dependency is checked against the whole set by <see cref="RoutineDependencies"/>.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="details">The details.</param>
	/// <param name="position">The place in the order.</param>
	/// <returns>The task, or a validation failure with a <see cref="RoutineErrors"/> code.</returns>
	public static Result<RoutineTask> Create(AccountId accountId, RoutineTaskDetails details, int position)
	{
		var task = new RoutineTask(accountId, position);
		var applied = task.Update(details);
		return applied.IsSuccess ? task : Result.Failure<RoutineTask>(applied.Error, applied.ResultExceptionType);
	}
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Replaces the details.
	/// </summary>
	/// <param name="details">The new details.</param>
	/// <returns>Success, or a validation failure with a <see cref="RoutineErrors"/> code.</returns>
	public Result Update(RoutineTaskDetails details)
	{
		ArgumentNullException.ThrowIfNull(details);
		if (!IsValid(details))
		{
			return Result.Failure(RoutineErrors.DetailsInvalid, ResultExceptionType.ValidationError);
		}

		Name = details.Name.Trim();
		Category = details.Category;
		DurationMinutes = details.DurationMinutes;
		IsRequired = details.IsRequired;
		Placement = details.Placement;
		Days = details.Days;
		DependsOnId = details.DependsOnId;
		Version++;
		return Result.Success();
	}

	/// <summary>
	/// Moves the task in the order.
	/// </summary>
	/// <param name="position">The new place.</param>
	public void MoveTo(int position)
	{
		if (Position != position)
		{
			Position = position;
			Version++;
		}
	}

	/// <summary>
	/// Removes the task from the routine.
	/// </summary>
	public void Archive()
	{
		IsArchived = true;
		Version++;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks the limits of the details.
	/// </summary>
	/// <param name="details">The details.</param>
	/// <returns><see langword="true"/> when they are usable.</returns>
	private static bool IsValid(RoutineTaskDetails details) =>
		!string.IsNullOrWhiteSpace(details.Name)
		&& details.Name.Trim().Length <= MaximumNameLength
		&& Enum.IsDefined(details.Category)
		&& Enum.IsDefined(details.Placement)
		&& details.DurationMinutes is >= 1 and <= MaximumDurationMinutes
		&& details.Days != Weekdays.None;
	#endregion
}
