namespace Veyra.Domain.Features.Scheduling;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Owns what differs from the usual week on one date of one account.
/// </summary>
public sealed class DayOverride : LightweightAggregateRoot<DayOverrideId>
{
	#region Constants
	/// <summary>
	/// The longest extra commute of a disruption in minutes.
	/// </summary>
	public const int MaximumExtraCommuteMinutes = 240;

	/// <summary>
	/// How far in the past a date can still be changed.
	/// </summary>
	public const int MaximumDaysBack = 31;

	/// <summary>
	/// How far ahead a date can be changed.
	/// </summary>
	public const int MaximumDaysAhead = 366;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the account.
	/// </summary>
	public AccountId AccountId { get; private set; } = null!; // Set by the factory and by EF Core before any read.

	/// <summary>
	/// Gets the date.
	/// </summary>
	public DateOnly Date { get; private set; }

	/// <summary>
	/// Gets what differs.
	/// </summary>
	public DayOverrideKind Kind { get; private set; }

	/// <summary>
	/// Gets the local start of work, only where the kind changes it.
	/// </summary>
	public TimeOnly? StartTime { get; private set; }

	/// <summary>
	/// Gets the extra commute in minutes; zero unless the kind is a disruption.
	/// </summary>
	public int ExtraCommuteMinutes { get; private set; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="DayOverride"/> class for the persistence layer.
	/// </summary>
	private DayOverride()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="DayOverride"/> class.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="date">The date.</param>
	private DayOverride(AccountId accountId, DateOnly date)
		: base(DayOverrideId.New())
	{
		AccountId = accountId;
		Date = date;
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Creates the override of a date.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="date">The date.</param>
	/// <param name="change">What differs.</param>
	/// <returns>The override, or a validation failure with a <see cref="ScheduleErrors"/> code.</returns>
	public static Result<DayOverride> Create(AccountId accountId, DateOnly date, DayChange change)
	{
		var created = new DayOverride(accountId, date);
		var applied = created.Change(change);
		return applied.IsSuccess ? created : Result.Failure<DayOverride>(applied.Error, applied.ResultExceptionType);
	}
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Replaces what differs on the date.
	/// </summary>
	/// <param name="change">What differs.</param>
	/// <returns>Success, or a validation failure with a <see cref="ScheduleErrors"/> code.</returns>
	public Result Change(DayChange change)
	{
		ArgumentNullException.ThrowIfNull(change);
		if (!IsValid(change))
		{
			return Result.Failure(ScheduleErrors.OverrideInvalid, ResultExceptionType.ValidationError);
		}

		Kind = change.Kind;
		StartTime = KeepsStartTime(change.Kind) ? change.StartTime : null;
		ExtraCommuteMinutes = change.Kind == DayOverrideKind.Disruption ? change.ExtraCommuteMinutes : 0;
		Version++;
		return Result.Success();
	}

	/// <summary>
	/// Checks whether a date is close enough to today to be changed.
	/// </summary>
	/// <param name="date">The date to change.</param>
	/// <param name="today">The current date in the home zone.</param>
	/// <returns><see langword="true"/> from <see cref="MaximumDaysBack"/> days before to <see cref="MaximumDaysAhead"/> days after today.</returns>
	public static bool IsAllowedDate(DateOnly date, DateOnly today) =>
		date >= today.AddDays(-MaximumDaysBack) && date <= today.AddDays(MaximumDaysAhead);

	/// <summary>
	/// Gives what differs as a value.
	/// </summary>
	/// <returns>The change.</returns>
	public DayChange ToChange() => new(Kind, StartTime, ExtraCommuteMinutes);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks whether a kind can carry a start time.
	/// </summary>
	/// <param name="kind">The kind.</param>
	/// <returns><see langword="true"/> for the kinds that describe work.</returns>
	private static bool KeepsStartTime(DayOverrideKind kind) =>
		kind is DayOverrideKind.EarlyStart or DayOverrideKind.LateStart or DayOverrideKind.RemoteWork or DayOverrideKind.WorkOnHoliday;

	/// <summary>
	/// Checks that a kind carries what it needs.
	/// </summary>
	/// <param name="change">What differs.</param>
	/// <returns><see langword="true"/> when complete.</returns>
	private static bool IsValid(DayChange change) => change.Kind switch
	{
		DayOverrideKind.EarlyStart or DayOverrideKind.LateStart => change.StartTime is not null,
		DayOverrideKind.Disruption => change.ExtraCommuteMinutes is >= 1 and <= MaximumExtraCommuteMinutes,
		_ => Enum.IsDefined(change.Kind),
	};
	#endregion
}
