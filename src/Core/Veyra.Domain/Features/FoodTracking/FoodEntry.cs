namespace Veyra.Domain.Features.FoodTracking;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Represents something a person ate, with its nutrients frozen at the time of logging.
/// </summary>
public sealed class FoodEntry : LightweightAggregateRoot<FoodEntryId>
{
	#region Constants
	/// <summary>
	/// The largest amount of one entry.
	/// </summary>
	public const int MaximumQuantity = 10000;

	/// <summary>
	/// The most energy of one unit of a quick entry.
	/// </summary>
	public const int MaximumQuickKcal = 10000;

	/// <summary>
	/// The most protein of a quick entry, in grams.
	/// </summary>
	public const int MaximumQuickProtein = 500;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the owner.
	/// </summary>
	public AccountId AccountId { get; private set; } = null!; // The persistence layer sets it through the constructor or the column.

	/// <summary>
	/// Gets when and how much.
	/// </summary>
	public Consumption Consumption { get; private set; } = null!; // Set by the factory and by EF Core before any read.

	/// <summary>
	/// Gets the local day, kept apart so that it can be searched.
	/// </summary>
	public DateOnly Date { get; private set; }

	/// <summary>
	/// Gets the moment, kept apart so that recent entries can be found.
	/// </summary>
	public DateTimeOffset ConsumedAtUtc { get; private set; }

	/// <summary>
	/// Gets what was eaten.
	/// </summary>
	public FoodSnapshot Snapshot { get; private set; } = null!; // Set by the factory and by EF Core before any read.

	/// <summary>
	/// Gets the energy and nutrients of the whole entry.
	/// </summary>
	public Nutrients Total => Snapshot.PerUnit.Scale(Consumption.Quantity).Rounded();
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="FoodEntry"/> class for the persistence layer.
	/// </summary>
	private FoodEntry()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="FoodEntry"/> class.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	/// <param name="snapshot">What was eaten.</param>
	/// <param name="consumption">When and how much.</param>
	private FoodEntry(AccountId accountId, FoodSnapshot snapshot, Consumption consumption)
		: base(FoodEntryId.New())
	{
		AccountId = accountId;
		Snapshot = snapshot;
		Consumption = consumption;
		Date = consumption.Date;
		ConsumedAtUtc = consumption.ConsumedAtUtc;
		Version = 1;
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Logs a food.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	/// <param name="snapshot">What was eaten.</param>
	/// <param name="consumption">When and how much.</param>
	/// <returns>The entry, or <c>Tracking.Entry.Invalid</c>.</returns>
	public static Result<FoodEntry> Create(AccountId accountId, FoodSnapshot snapshot, Consumption consumption)
	{
		ArgumentNullException.ThrowIfNull(snapshot);
		ArgumentNullException.ThrowIfNull(consumption);
		var isValid = Enum.IsDefined(consumption.Meal) && IsQuantity(consumption.Quantity)
			&& !string.IsNullOrWhiteSpace(snapshot.Name) && snapshot.PerUnit.Kcal is >= 0 and <= MaximumQuickKcal && snapshot.PerUnit.Protein >= 0
			&& (snapshot.Source != FoodSource.QuickAdd || snapshot.PerUnit.Protein <= MaximumQuickProtein);
		return isValid ? new FoodEntry(accountId, snapshot, consumption) : Result.Failure<FoodEntry>(FoodEntryErrors.Invalid);
	}
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Changes the amount; the values follow from the frozen snapshot, never from the catalogue.
	/// </summary>
	/// <param name="quantity">The new amount.</param>
	/// <returns>Success, or <c>Tracking.Entry.Invalid</c>.</returns>
	public Result ChangeQuantity(decimal quantity)
	{
		if (!IsQuantity(quantity))
		{
			return Result.Failure(FoodEntryErrors.Invalid);
		}

		Consumption = Consumption with { Quantity = quantity };
		Version++;
		return Result.Success();
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks that an amount is positive and not absurd.
	/// </summary>
	/// <param name="quantity">The amount.</param>
	/// <returns><see langword="true"/> when the amount can be logged.</returns>
	private static bool IsQuantity(decimal quantity) => quantity is > 0 and <= MaximumQuantity;
	#endregion
}
