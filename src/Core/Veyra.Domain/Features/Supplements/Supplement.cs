namespace Veyra.Domain.Features.Supplements;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Routines;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Owns one supplement or medicine a person tracks. The tracking is informational.
/// </summary>
public sealed class Supplement : LightweightAggregateRoot<SupplementId>
{
	#region Constants
	/// <summary>
	/// The most characters of a supplement or medication name.
	/// </summary>
	public const int MaximumNameLength = 120;

	/// <summary>
	/// The most characters of the free dose text.
	/// </summary>
	public const int MaximumDoseLength = 80;

	/// <summary>
	/// The most times a day.
	/// </summary>
	public const int MaximumTimes = 6;
	#endregion

	#region Fields
	/// <summary>
	/// The times behind <see cref="Times"/>.
	/// </summary>
	private readonly List<TimeOnly> times = [];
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
	/// Gets whether it is a supplement or a medicine.
	/// </summary>
	public SupplementKind Kind { get; private set; }

	/// <summary>
	/// Gets who proposed it.
	/// </summary>
	public SupplementOrigin Origin { get; private set; }

	/// <summary>
	/// Gets the dose as entered.
	/// </summary>
	public string DoseText { get; private set; } = string.Empty;

	/// <summary>
	/// Gets the days it is taken.
	/// </summary>
	public Weekdays Weekdays { get; private set; }

	/// <summary>
	/// Gets a value indicating whether reminders are on.
	/// </summary>
	public bool RemindersEnabled { get; private set; }

	/// <summary>
	/// Gets a value indicating whether the item is archived.
	/// </summary>
	public bool IsArchived { get; private set; }

	/// <summary>
	/// Gets the times of day in order.
	/// </summary>
	public IReadOnlyCollection<TimeOnly> Times => times.AsReadOnly();
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="Supplement"/> class for the persistence layer.
	/// </summary>
	private Supplement()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="Supplement"/> class.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	private Supplement(AccountId accountId)
		: base(SupplementId.New())
	{
		AccountId = accountId;
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Adds an item.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	/// <param name="details">The entered details.</param>
	/// <returns>The item, or a validation failure.</returns>
	public static Result<Supplement> Create(AccountId accountId, SupplementDetails details)
	{
		var supplement = new Supplement(accountId);
		var updated = supplement.Update(details);
		return updated.IsSuccess ? supplement : Result.Failure<Supplement>(updated.Error, updated.ResultExceptionType);
	}
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Replaces the details.
	/// </summary>
	/// <param name="details">The details.</param>
	/// <returns>Success, or a validation failure.</returns>
	public Result Update(SupplementDetails details)
	{
		ArgumentNullException.ThrowIfNull(details);
		if (!IsAllowed(details))
		{
			return Result.Failure(SupplementErrors.Invalid);
		}

		Name = details.Name;
		Kind = details.Kind;
		Origin = details.Origin;
		DoseText = details.DoseText;
		Weekdays = details.Weekdays;
		RemindersEnabled = details.RemindersEnabled;
		times.Clear();
		times.AddRange(details.Times.Distinct().Order());
		Version++;
		return Result.Success();
	}

	/// <summary>
	/// Archives the item. Its dose history stays.
	/// </summary>
	public void Archive()
	{
		IsArchived = true;
		Version++;
	}

	/// <summary>
	/// Checks whether a dose is planned.
	/// </summary>
	/// <param name="date">The date.</param>
	/// <param name="slot">The time.</param>
	/// <returns>True when the item is in use and planned then.</returns>
	public bool IsPlanned(DateOnly date, TimeOnly slot) => !IsArchived && IsPlannedOn(date) && times.Contains(slot);

	/// <summary>
	/// Checks whether the item is taken on a date.
	/// </summary>
	/// <param name="date">The date.</param>
	/// <returns>True when the weekday is chosen.</returns>
	public bool IsPlannedOn(DateOnly date) => Weekdays.HasFlag(date.DayOfWeek.ToWeekdays());

	/// <summary>
	/// Gives the details as one value.
	/// </summary>
	/// <returns>The details.</returns>
	public SupplementDetails ToDetails() => new(Name, Kind, Origin, DoseText, Weekdays, times.ToList(), RemindersEnabled);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks the entered values.
	/// </summary>
	/// <param name="details">The details.</param>
	/// <returns>True when allowed.</returns>
	private static bool IsAllowed(SupplementDetails details) =>
		!string.IsNullOrWhiteSpace(details.Name)
		&& details.Name.Length <= MaximumNameLength
		&& details.DoseText is { Length: <= MaximumDoseLength }
		&& details.Weekdays != Weekdays.None
		&& details.Times.Count is > 0 and <= MaximumTimes;
	#endregion
}
