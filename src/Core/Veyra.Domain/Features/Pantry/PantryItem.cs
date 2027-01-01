namespace Veyra.Domain.Features.Pantry;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds one stored item of a person with the history of its quantity.
/// </summary>
public sealed class PantryItem : LightweightAggregateRoot<PantryItemId>
{
	#region Fields
	/// <summary>
	/// The adjustments.
	/// </summary>
	private readonly List<PantryAdjustment> adjustments = [];
	#endregion

	#region Properties
	/// <summary>
	/// Gets the owner.
	/// </summary>
	public AccountId AccountId { get; private set; } = null!; // Set by the factory and by EF Core before any read.

	/// <summary>
	/// Gets the catalogue ingredient, or nothing for a free name.
	/// </summary>
	public Guid? IngredientId { get; private set; }

	/// <summary>
	/// Gets the free name, or nothing for an ingredient.
	/// </summary>
	public string? Name { get; private set; }

	/// <summary>
	/// Gets the stored amount.
	/// </summary>
	public decimal Quantity { get; private set; }

	/// <summary>
	/// Gets the unit of the amount.
	/// </summary>
	public QuantityUnit Unit { get; private set; }

	/// <summary>
	/// Gets the last day of use, when known.
	/// </summary>
	public DateOnly? ExpiresOn { get; private set; }

	/// <summary>
	/// Gets where the item is kept.
	/// </summary>
	public StorageKind Storage { get; private set; }

	/// <summary>
	/// Gets the changes of the quantity.
	/// </summary>
	public IReadOnlyCollection<PantryAdjustment> Adjustments => adjustments.AsReadOnly();
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="PantryItem"/> class for persistence.
	/// </summary>
	private PantryItem()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="PantryItem"/> class.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	private PantryItem(AccountId accountId)
		: base(PantryItemId.New())
	{
		AccountId = accountId;
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Stores a new item.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	/// <param name="details">The item.</param>
	/// <param name="reason">Why it was added.</param>
	/// <param name="now">The current time.</param>
	/// <returns>The item, or <c>Pantry.Item.Invalid</c>.</returns>
	public static Result<PantryItem> Create(AccountId accountId, PantryItemDetails details, AdjustmentReason reason, DateTimeOffset now)
	{
		var item = new PantryItem(accountId);
		var changed = item.Change(details, reason, now);
		return changed.IsSuccess ? item : Result.Failure<PantryItem>(changed.Error, changed.ResultExceptionType);
	}
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Replaces the description; a different quantity is recorded as a change.
	/// </summary>
	/// <param name="details">The item.</param>
	/// <param name="reason">The reason recorded when the quantity differs.</param>
	/// <param name="now">The current time.</param>
	/// <returns>Success, or <c>Pantry.Item.Invalid</c>.</returns>
	public Result Change(PantryItemDetails details, AdjustmentReason reason, DateTimeOffset now)
	{
		if (details?.IsValid != true)
		{
			return Result.Failure(PantryErrors.Invalid);
		}

		var delta = details.Quantity - Quantity;
		if (delta != 0)
		{
			adjustments.Add(new PantryAdjustment(delta, reason, now));
		}

		IngredientId = details.IngredientId;
		Name = details.IngredientId is null ? details.Name?.Trim() : null;
		Quantity = details.Quantity;
		Unit = details.Unit;
		ExpiresOn = details.ExpiresOn;
		Storage = details.Storage;
		Version++;
		return Result.Success();
	}

	/// <summary>
	/// Adds or removes a quantity.
	/// </summary>
	/// <param name="delta">The change.</param>
	/// <param name="reason">The reason.</param>
	/// <param name="now">The current time.</param>
	/// <returns>Success, <c>Pantry.Item.AdjustmentInvalid</c>, <c>Pantry.Item.NotEnoughStock</c> (conflict) or <c>Pantry.Item.Invalid</c>.</returns>
	public Result Adjust(decimal delta, AdjustmentReason reason, DateTimeOffset now)
	{
		if (!Fits(delta, reason))
		{
			return Result.Failure(PantryErrors.AdjustmentInvalid);
		}

		if (Quantity + delta < 0)
		{
			return Result.Failure(PantryErrors.NotEnoughStock, ResultExceptionType.Conflict);
		}

		return Change(new PantryItemDetails(IngredientId, Name, Quantity + delta, Unit, ExpiresOn, Storage), reason, now);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks that the direction of a change suits its reason.
	/// </summary>
	/// <param name="delta">The change.</param>
	/// <param name="reason">The reason.</param>
	/// <returns><see langword="true"/> when they fit.</returns>
	private static bool Fits(decimal delta, AdjustmentReason reason) => reason switch
	{
		AdjustmentReason.Bought => delta > 0,
		AdjustmentReason.Used or AdjustmentReason.Discarded => delta < 0,
		AdjustmentReason.Corrected or AdjustmentReason.Planned => delta != 0,
		_ => false,
	};
	#endregion
}
