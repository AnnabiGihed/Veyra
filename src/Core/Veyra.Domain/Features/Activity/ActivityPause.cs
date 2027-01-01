namespace Veyra.Domain.Features.Activity;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : A period without planned activity, for rest, illness or injury.
/// </summary>
public sealed class ActivityPause : LightweightAggregateRoot<ActivityPauseId>
{
	#region Properties
	/// <summary>
	/// Gets the owner.
	/// </summary>
	public AccountId AccountId { get; private set; } = null!; // The persistence layer sets it through the constructor or the column.

	/// <summary>
	/// Gets the reason.
	/// </summary>
	public PauseReason Reason { get; private set; }

	/// <summary>
	/// Gets the first day.
	/// </summary>
	public DateOnly From { get; private set; }

	/// <summary>
	/// Gets the last day, when known.
	/// </summary>
	public DateOnly? To { get; private set; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="ActivityPause"/> class for the persistence layer.
	/// </summary>
	private ActivityPause()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="ActivityPause"/> class.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	private ActivityPause(AccountId accountId)
		: base(ActivityPauseId.New())
	{
		AccountId = accountId;
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Starts a pause.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	/// <param name="reason">The reason.</param>
	/// <param name="from">The first day.</param>
	/// <param name="to">The last day, if known.</param>
	/// <returns>The pause, or a validation failure.</returns>
	public static Result<ActivityPause> Create(AccountId accountId, PauseReason reason, DateOnly from, DateOnly? to) =>
		to < from
			? Result.Failure<ActivityPause>(ActivityErrors.PauseInvalid)
			: new ActivityPause(accountId) { Reason = reason, From = from, To = to, Version = 1 };
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Checks whether a day falls in the pause.
	/// </summary>
	/// <param name="date">The day.</param>
	/// <returns>True when it does.</returns>
	public bool Covers(DateOnly date) => date >= From && !(date > To);

	/// <summary>
	/// Ends the pause.
	/// </summary>
	/// <param name="lastDay">The last paused day.</param>
	/// <returns>Success, or a validation failure when before the start.</returns>
	public Result End(DateOnly lastDay)
	{
		if (lastDay < From)
		{
			return Result.Failure(ActivityErrors.PauseInvalid);
		}

		To = lastDay;
		Version++;
		return Result.Success();
	}
	#endregion
}
