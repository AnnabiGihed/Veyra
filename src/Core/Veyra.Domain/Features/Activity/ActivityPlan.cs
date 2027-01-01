namespace Veyra.Domain.Features.Activity;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Owns one weekly slot of activity.
/// </summary>
public sealed class ActivityPlan : LightweightAggregateRoot<ActivityPlanId>
{
	#region Constants
	/// <summary>
	/// The shortest activity in minutes.
	/// </summary>
	public const int MinimumMinutes = 5;

	/// <summary>
	/// The longest activity in minutes.
	/// </summary>
	public const int MaximumMinutes = 300;

	/// <summary>
	/// The longest preparation or travel.
	/// </summary>
	private const int MaximumSideMinutes = 240;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the owner.
	/// </summary>
	public AccountId AccountId { get; private set; } = null!; // The persistence layer sets it through the constructor or the column.

	/// <summary>
	/// Gets the date the slot was planned.
	/// </summary>
	public DateOnly CreatedOn { get; private set; }

	/// <summary>
	/// Gets the day of the week.
	/// </summary>
	public DayOfWeek Weekday { get; private set; }

	/// <summary>
	/// Gets what the slot is tied to.
	/// </summary>
	public ActivityAnchor Anchor { get; private set; }

	/// <summary>
	/// Gets the time.
	/// </summary>
	public TimeOnly? Time { get; private set; }

	/// <summary>
	/// Gets the kind.
	/// </summary>
	public ActivityKind Kind { get; private set; }

	/// <summary>
	/// Gets the duration.
	/// </summary>
	public int Minutes { get; private set; }

	/// <summary>
	/// Gets a value indicating whether it happens outside.
	/// </summary>
	public bool IsOutdoor { get; private set; }

	/// <summary>
	/// Gets the indoor alternative.
	/// </summary>
	public ActivityKind? IndoorAlternative { get; private set; }

	/// <summary>
	/// Gets the preparation minutes.
	/// </summary>
	public int PreparationMinutes { get; private set; }

	/// <summary>
	/// Gets the travel minutes.
	/// </summary>
	public int TravelMinutes { get; private set; }

	/// <summary>
	/// Gets the day of the occurrence the person moved last.
	/// </summary>
	public DateOnly? RescheduledFrom { get; private set; }

	/// <summary>
	/// Gets the day that occurrence was moved to.
	/// </summary>
	public DateOnly? RescheduledTo { get; private set; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="ActivityPlan"/> class for the persistence layer.
	/// </summary>
	private ActivityPlan()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="ActivityPlan"/> class.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	/// <param name="createdOn">The date of planning.</param>
	private ActivityPlan(AccountId accountId, DateOnly createdOn)
		: base(ActivityPlanId.New())
	{
		AccountId = accountId;
		CreatedOn = createdOn;
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Plans a weekly slot.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	/// <param name="slot">The slot.</param>
	/// <param name="today">The current date.</param>
	/// <returns>The plan, or a validation failure.</returns>
	public static Result<ActivityPlan> Create(AccountId accountId, ActivitySlot slot, DateOnly today)
	{
		var plan = new ActivityPlan(accountId, today);
		var updated = plan.Update(slot);
		return updated.IsSuccess ? plan : Result.Failure<ActivityPlan>(updated.Error, updated.ResultExceptionType);
	}
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Replaces the slot.
	/// </summary>
	/// <param name="slot">The slot.</param>
	/// <returns>Success, or a validation failure.</returns>
	public Result Update(ActivitySlot slot)
	{
		ArgumentNullException.ThrowIfNull(slot);
		if (!IsAllowed(slot))
		{
			return Result.Failure(ActivityErrors.PlanInvalid);
		}

		Weekday = slot.Weekday;
		Anchor = slot.Anchor;
		Time = slot.Anchor == ActivityAnchor.AtTime ? slot.Time : null;
		Kind = slot.Kind;
		Minutes = slot.Minutes;
		IsOutdoor = slot.IsOutdoor;
		IndoorAlternative = slot.IndoorAlternative;
		PreparationMinutes = slot.PreparationMinutes;
		TravelMinutes = slot.TravelMinutes;
		Version++;
		return Result.Success();
	}

	/// <summary>
	/// Checks whether the activity takes place on a date, counting the moved occurrence.
	/// </summary>
	/// <param name="date">The date.</param>
	/// <returns><see langword="true"/> on its weekday, unless moved away, and on the day it was moved to.</returns>
	public bool OccursOn(DateOnly date) => date == RescheduledTo || (date.DayOfWeek == Weekday && date != RescheduledFrom);

	/// <summary>
	/// Moves one occurrence to the suggested day; the weekly slot stays.
	/// </summary>
	/// <param name="accepted">The suggestion as the person read it.</param>
	/// <param name="week">The current plans, sessions and pauses.</param>
	/// <param name="today">The current date.</param>
	/// <returns>Success, or <c>Activity.Reschedule.Stale</c> (a conflict) when the suggestion no longer holds.</returns>
	public Result Accept(RescheduleSuggestion accepted, ActivityWeek week, DateOnly today)
	{
		ArgumentNullException.ThrowIfNull(accepted);
		if (accepted.PlanId != Id.Value || Rescheduling.Suggest(week, today) != accepted)
		{
			return Result.Failure(ActivityErrors.RescheduleStale, ResultExceptionType.Conflict);
		}

		RescheduledFrom = accepted.MissedOn;
		RescheduledTo = accepted.SuggestedOn;
		Version++;
		return Result.Success();
	}

	/// <summary>
	/// Gives the slot as one value.
	/// </summary>
	/// <returns>The slot.</returns>
	public ActivitySlot ToSlot() => new(Weekday, Anchor, Time, Kind, Minutes, IsOutdoor, IndoorAlternative, PreparationMinutes, TravelMinutes);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks the values of a slot.
	/// </summary>
	/// <param name="slot">The slot.</param>
	/// <returns>True when allowed.</returns>
	private static bool IsAllowed(ActivitySlot slot) =>
		Enum.IsDefined(slot.Weekday)
		&& (slot.Anchor != ActivityAnchor.AtTime || slot.Time is not null)
		&& slot.Minutes is >= MinimumMinutes and <= MaximumMinutes
		&& slot.PreparationMinutes is >= 0 and <= MaximumSideMinutes
		&& slot.TravelMinutes is >= 0 and <= MaximumSideMinutes;
	#endregion
}
