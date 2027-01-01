namespace Veyra.Domain.Features.Shopping;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds what to buy for one trip window.
/// </summary>
public sealed class ShoppingList : LightweightAggregateRoot<ShoppingListId>
{
	#region Constants
	/// <summary>
	/// The longest window of a list.
	/// </summary>
	public const int MaximumWindowDays = 31;

	/// <summary>
	/// The longest name a person types for a line. A line of an ingredient takes its whole catalogue name, up to
	/// <see cref="LocalizedText.MaximumLength"/>.
	/// </summary>
	public const int MaximumNameLength = 120;

	/// <summary>
	/// The largest quantity of a line.
	/// </summary>
	public const int MaximumQuantity = 100_000;

	/// <summary>
	/// The largest amount of money entered.
	/// </summary>
	public const int MaximumAmountEur = 100_000;

	/// <summary>
	/// The stored decimals of an amount.
	/// </summary>
	private const int StoredDecimals = 3;
	#endregion

	#region Fields
	/// <summary>
	/// The lines.
	/// </summary>
	private readonly List<ShoppingLine> lines = [];
	#endregion

	#region Properties
	/// <summary>
	/// Gets the owner.
	/// </summary>
	public AccountId AccountId { get; private set; } = null!; // Set by the factory and by EF Core before any read.

	/// <summary>
	/// Gets the first day of the window.
	/// </summary>
	public DateOnly From { get; private set; }

	/// <summary>
	/// Gets the last day of the window.
	/// </summary>
	public DateOnly To { get; private set; }

	/// <summary>
	/// Gets the revision of the content.
	/// </summary>
	public int Revision { get; private set; }

	/// <summary>
	/// Gets the meal plan revisions the content was computed from.
	/// </summary>
	public string MealMark { get; private set; } = string.Empty;

	/// <summary>
	/// Gets the state of the trip.
	/// </summary>
	public ShoppingListStatus Status { get; private set; }

	/// <summary>
	/// Gets the amount paid for the trip.
	/// </summary>
	public decimal? ActualTotalEur { get; private set; }

	/// <summary>
	/// Gets when the list was made.
	/// </summary>
	public DateTimeOffset CreatedAtUtc { get; private set; }

	/// <summary>
	/// Gets when the trip ended.
	/// </summary>
	public DateTimeOffset? ClosedAtUtc { get; private set; }

	/// <summary>
	/// Gets the lines.
	/// </summary>
	public IReadOnlyCollection<ShoppingLine> Lines => lines.AsReadOnly();

	/// <summary>
	/// Gets the computed lines the person removed.
	/// </summary>
	public IReadOnlyList<DismissedNeed> Dismissed { get; private set; } = [];

	/// <summary>
	/// Gets a value indicating whether something is still to buy.
	/// </summary>
	public bool IsIncomplete => lines.Exists(line => line.ToBuy > 0 && !line.IsChecked);
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="ShoppingList"/> class for persistence.
	/// </summary>
	private ShoppingList()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="ShoppingList"/> class.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	private ShoppingList(AccountId accountId)
		: base(ShoppingListId.New())
	{
		AccountId = accountId;
		Version = 1;
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Makes a list.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	/// <param name="from">The first day.</param>
	/// <param name="to">The last day.</param>
	/// <param name="mealMark">The meal plan revisions used.</param>
	/// <param name="drafts">The computed lines.</param>
	/// <param name="now">The current time.</param>
	/// <returns>The list, or <c>Shopping.List.WindowInvalid</c>.</returns>
	public static Result<ShoppingList> Create(AccountId accountId, DateOnly from, DateOnly to, string mealMark, IReadOnlyList<LineDraft> drafts, DateTimeOffset now)
	{
		ArgumentNullException.ThrowIfNull(drafts);
		if (to < from || to.DayNumber - from.DayNumber >= MaximumWindowDays)
		{
			return Result.Failure<ShoppingList>(ShoppingErrors.WindowInvalid);
		}

		var list = new ShoppingList(accountId) { From = from, To = to, MealMark = mealMark, Revision = 1, CreatedAtUtc = now };
		list.lines.AddRange(drafts.Select(draft => new ShoppingLine(draft, false)));
		return list;
	}
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Checks that the caller saw the current state and that the trip is still open.
	/// </summary>
	/// <param name="expectedVersion">The version that was read.</param>
	/// <returns>Success, <c>Shopping.List.Closed</c> or <c>Shopping.List.VersionMismatch</c> (both conflicts).</returns>
	public Result Expect(int expectedVersion)
	{
		var open = EnsureOpen();
		if (open.IsFailure)
		{
			return open;
		}

		return expectedVersion == Version ? Result.Success() : Result.Failure(ShoppingErrors.VersionMismatch, ResultExceptionType.Conflict);
	}

	/// <summary>
	/// Refuses to compute a list again once its window is over.
	/// </summary>
	/// <param name="today">The date of the person.</param>
	/// <returns>Success, or <c>Shopping.List.WindowOver</c> (a conflict).</returns>
	public Result EnsureNotOver(DateOnly today) =>
		today > To ? Result.Failure(ShoppingErrors.WindowOver, ResultExceptionType.Conflict) : Result.Success();

	/// <summary>
	/// Takes over newly computed lines, whose amounts to buy already allow for the pantry and for what was bought (see
	/// <see cref="StockEstimate"/>). Bought lines never change. A line with an edited amount keeps it, one other line asks
	/// for the rest, and lines that ask for nothing beside others are removed. Of a removed line only what is needed
	/// beyond the removed amount is asked. Lines of the same need (ingredient of the meals and unit) keep their
	/// identifier; manual lines stay.
	/// </summary>
	/// <param name="drafts">The computed lines.</param>
	/// <param name="mealMark">The meal plan revisions used.</param>
	/// <param name="refusedIds">Chosen substitutes the person may no longer have.</param>
	/// <returns>Success, or <c>Shopping.List.Closed</c>.</returns>
	public Result Regenerate(IReadOnlyList<LineDraft> drafts, string mealMark, IReadOnlySet<Guid> refusedIds)
	{
		ArgumentNullException.ThrowIfNull(drafts);
		ArgumentNullException.ThrowIfNull(refusedIds);
		var open = EnsureOpen();
		if (open.IsFailure)
		{
			return open;
		}

		foreach (var key in Needs(drafts))
		{
			Reconcile(key, drafts, refusedIds);
		}

		MealMark = mealMark;
		return Revise();
	}

	/// <summary>
	/// Gives what the bought lines hold that the estimate of what is left has to count. A substitute that is refused by
	/// now counts for nothing. A line whose amount the person lowered counts for the need it showed when it was bought.
	/// </summary>
	/// <param name="refusedIds">Chosen substitutes the person may no longer have.</param>
	/// <param name="zone">The time zone of the person, which dates the purchases.</param>
	/// <returns>The purchases.</returns>
	public IReadOnlyList<PurchasedStock> Purchases(IReadOnlySet<Guid> refusedIds, TimeZoneInfo zone)
	{
		ArgumentNullException.ThrowIfNull(refusedIds);
		ArgumentNullException.ThrowIfNull(zone);
		return
		[
			.. lines.Where(line => line.IsBought && line.OriginIngredientId is not null && !line.HoldsRefused(refusedIds))
				.Select(line => new PurchasedStock(
					line.OriginIngredientId.GetValueOrDefault(),
					line.IngredientId.GetValueOrDefault(),
					line.Covers(),
					line.Unit,
					DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(line.CheckedAtUtc.GetValueOrDefault(), zone).DateTime)))
		];
	}

	/// <summary>
	/// Adds a line of the person's own.
	/// </summary>
	/// <param name="draft">The line.</param>
	/// <returns>The stable identifier of the line, <c>Shopping.Line.Invalid</c> or <c>Shopping.List.Closed</c>. The amount
	/// is kept to three decimals and must still be more than zero then.</returns>
	public Result<Guid> AddLine(LineDraft draft)
	{
		ArgumentNullException.ThrowIfNull(draft);
		var open = EnsureOpen();
		if (open.IsFailure)
		{
			return Result.Failure<Guid>(open.Error, open.ResultExceptionType);
		}

		var needed = Math.Round(draft.Needed, StoredDecimals);
		var longest = draft.IngredientId is null ? MaximumNameLength : LocalizedText.MaximumLength;
		if (string.IsNullOrWhiteSpace(draft.Name) || draft.Name.Length > longest || needed is <= 0 or > MaximumQuantity)
		{
			return Result.Failure<Guid>(ShoppingErrors.LineInvalid);
		}

		var line = new ShoppingLine(draft with { Needed = needed }, true);
		lines.Add(line);
		Revise();
		return line.StableId;
	}

	/// <summary>
	/// Finds a line that may still be changed: the trip is open and the line is not checked off.
	/// </summary>
	/// <param name="stableId">The line.</param>
	/// <returns>The line, <c>Shopping.List.Closed</c>, <c>Shopping.Line.NotFound</c> or <c>Shopping.Line.Checked</c> (a conflict).</returns>
	public Result<ShoppingLine> FindEditable(Guid stableId)
	{
		var open = EnsureOpen();
		if (open.IsFailure)
		{
			return Result.Failure<ShoppingLine>(open.Error, open.ResultExceptionType);
		}

		var line = lines.Find(candidate => candidate.StableId == stableId);
		if (line is null)
		{
			return Result.Failure<ShoppingLine>(ShoppingErrors.LineNotFound, ResultExceptionType.NotFound);
		}

		return line.IsChecked ? Result.Failure<ShoppingLine>(ShoppingErrors.LineChecked, ResultExceptionType.Conflict) : line;
	}

	/// <summary>
	/// Changes the amount to buy or the product of a line. What the meals need stays on the line.
	/// </summary>
	/// <param name="stableId">The line.</param>
	/// <param name="quantity">The new amount to buy, in the unit of the line.</param>
	/// <param name="pack">The pack of the new product.</param>
	/// <returns>Success, a failure of <see cref="FindEditable"/> or <c>Shopping.Line.Invalid</c>.</returns>
	public Result EditLine(Guid stableId, decimal? quantity, PackOption? pack)
	{
		var found = FindEditable(stableId);
		if (found.IsFailure)
		{
			return found;
		}

		decimal? rounded = quantity is { } asked ? Math.Round(asked, StoredDecimals) : null;
		if ((rounded is null && pack is null) || rounded is <= 0 or > MaximumQuantity)
		{
			return Result.Failure(ShoppingErrors.LineInvalid);
		}

		found.Value.Edit(rounded, pack);
		return Revise();
	}

	/// <summary>
	/// Replaces the ingredient of a line with a substitute the line offers, remembering what the meals asked for.
	/// </summary>
	/// <param name="stableId">The line.</param>
	/// <param name="replacement">The substitute.</param>
	/// <param name="rules">The rules of the person.</param>
	/// <returns>Success, a failure of <see cref="FindEditable"/>, <c>Shopping.Line.SubstituteNotOffered</c> or <c>Shopping.Line.SubstituteNotAllowed</c>.</returns>
	public Result ReplaceLine(Guid stableId, LineReplacement replacement, DietaryRules rules)
	{
		ArgumentNullException.ThrowIfNull(replacement);
		ArgumentNullException.ThrowIfNull(rules);
		var found = FindEditable(stableId);
		if (found.IsFailure)
		{
			return found;
		}

		if (!found.Value.Offers(replacement.IngredientId))
		{
			return Result.Failure(ShoppingErrors.SubstituteNotOffered);
		}

		if (rules.Reject(replacement.IngredientId, replacement.Details) is not null)
		{
			return Result.Failure(ShoppingErrors.SubstituteNotAllowed);
		}

		found.Value.Substitute(replacement);
		return Revise();
	}

	/// <summary>
	/// Removes a line. A computed line is remembered, so that a recomputation does not bring it back unasked.
	/// </summary>
	/// <param name="stableId">The line.</param>
	/// <returns>Success, <c>Shopping.Line.NotFound</c> or <c>Shopping.List.Closed</c>.</returns>
	public Result RemoveLine(Guid stableId)
	{
		var open = EnsureOpen();
		if (open.IsFailure)
		{
			return open;
		}

		var removed = lines.Find(line => line.StableId == stableId);
		if (removed is null)
		{
			return Result.Failure(ShoppingErrors.LineNotFound, ResultExceptionType.NotFound);
		}

		if (removed is { IsManual: false, OriginIngredientId: { } ingredient })
		{
			Dismiss(ingredient, removed);
		}

		lines.Remove(removed);
		return Revise();
	}

	/// <summary>
	/// Puts a line in the basket with the amount the person saw when they did it, which may have changed since. What the
	/// line asks beyond it stays to buy on a line of its own.
	/// </summary>
	/// <param name="stableId">The line.</param>
	/// <param name="seen">The line as the person saw it.</param>
	/// <param name="actualPriceEur">The amount paid for it, or <see langword="null"/> to keep what is recorded.</param>
	/// <param name="now">When the person did it, which dates the purchase. A line already in the basket keeps its amount and date.</param>
	/// <returns>Success, <c>Shopping.Line.NotFound</c>, <c>Shopping.Line.Invalid</c> without a usable amount or without the
	/// ingredient of the line, <c>Shopping.Line.Changed</c> when the line now holds another ingredient,
	/// <c>Shopping.List.AmountInvalid</c> or <c>Shopping.List.Closed</c>.</returns>
	public Result Buy(Guid stableId, SeenLine seen, decimal? actualPriceEur, DateTimeOffset now)
	{
		ArgumentNullException.ThrowIfNull(seen);
		var found = FindCheckable(stableId, actualPriceEur);
		if (found.IsFailure)
		{
			return found;
		}

		var held = found.Value.IngredientId;
		if (seen.Quantity is not { } quantity
			|| quantity is < 0 or > MaximumQuantity
			|| seen.Packs is < 1 or > MaximumQuantity
			|| (seen.IngredientId is null && held is not null))
		{
			return Result.Failure(ShoppingErrors.LineInvalid);
		}

		// Booking it would record food as bought that was not, and drop the need the line stands for now.
		if (seen.IngredientId != held)
		{
			return Result.Failure(ShoppingErrors.LineChanged, ResultExceptionType.Conflict);
		}

		var rest = found.Value.Check(Math.Round(quantity, StoredDecimals), seen.ProductId, seen.Packs, actualPriceEur, now);
		if (rest is not null)
		{
			lines.Add(rest);
			Revision++;
		}

		Version++;
		return Result.Success();
	}

	/// <summary>
	/// Takes a line out of the basket, which removes its purchase date and the amount paid.
	/// </summary>
	/// <param name="stableId">The line.</param>
	/// <returns>Success, <c>Shopping.Line.NotFound</c> (not found) or <c>Shopping.List.Closed</c> (a conflict).</returns>
	public Result Uncheck(Guid stableId)
	{
		var found = FindCheckable(stableId, actualPriceEur: null);
		if (found.IsFailure)
		{
			return found;
		}

		found.Value.Uncheck();
		Version++;
		return Result.Success();
	}

	/// <summary>
	/// Ends the trip as shopped.
	/// </summary>
	/// <param name="actualTotalEur">The amount paid.</param>
	/// <param name="now">The current time.</param>
	/// <returns>Success, <c>Shopping.List.AmountInvalid</c> or <c>Shopping.List.Closed</c>.</returns>
	public Result Complete(decimal? actualTotalEur, DateTimeOffset now)
	{
		if (actualTotalEur is < 0 or > MaximumAmountEur)
		{
			return Result.Failure(ShoppingErrors.AmountInvalid);
		}

		var closed = Close(ShoppingListStatus.Done, now);
		if (closed.IsSuccess)
		{
			ActualTotalEur = actualTotalEur;
		}

		return closed;
	}

	/// <summary>
	/// Ends the trip as not shopped.
	/// </summary>
	/// <param name="now">The current time.</param>
	/// <returns>Success, or <c>Shopping.List.Closed</c>.</returns>
	public Result Skip(DateTimeOffset now) => Close(ShoppingListStatus.Skipped, now);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Gives every need the list knows of: asked for by coming meals, on a computed line, or removed.
	/// </summary>
	/// <param name="drafts">The computed lines.</param>
	/// <returns>The needs, those of the computed lines first and in their order.</returns>
	private List<NeedKey> Needs(IReadOnlyList<LineDraft> drafts) =>
	[
		.. drafts.Select(draft => new NeedKey(draft.IngredientId, draft.Unit))
			.Concat(lines.Where(line => !line.IsManual).Select(line => new NeedKey(line.OriginIngredientId, line.Unit)))
			.Concat(Dismissed.Select(need => new NeedKey(need.IngredientId, need.Unit)))
			.Distinct()
	];

	/// <summary>
	/// Brings the lines and the removal of one need up to date.
	/// </summary>
	/// <param name="key">The need.</param>
	/// <param name="drafts">The computed lines.</param>
	/// <param name="refusedIds">Chosen substitutes the person may no longer have.</param>
	private void Reconcile(NeedKey key, IReadOnlyList<LineDraft> drafts, IReadOnlySet<Guid> refusedIds)
	{
		var removal = Dismissed.FirstOrDefault(need => new NeedKey(need.IngredientId, need.Unit) == key);
		var remembered = new NeedReconciliation(lines, key, drafts, refusedIds).Apply(removal);
		if (removal != remembered)
		{
			Dismissed = [.. Dismissed.Where(need => need != removal), .. remembered is null ? Array.Empty<DismissedNeed>() : [remembered]];
		}
	}

	/// <summary>
	/// Finds the line of a check, while the list takes one.
	/// </summary>
	/// <param name="stableId">The line.</param>
	/// <param name="actualPriceEur">The amount paid.</param>
	/// <returns>The line, <c>Shopping.Line.NotFound</c>, <c>Shopping.List.AmountInvalid</c> or <c>Shopping.List.Closed</c>.</returns>
	private Result<ShoppingLine> FindCheckable(Guid stableId, decimal? actualPriceEur)
	{
		var open = EnsureOpen();
		if (open.IsFailure)
		{
			return Result.Failure<ShoppingLine>(open.Error, open.ResultExceptionType);
		}

		var line = lines.Find(candidate => candidate.StableId == stableId);
		if (line is null)
		{
			return Result.Failure<ShoppingLine>(ShoppingErrors.LineNotFound, ResultExceptionType.NotFound);
		}

		return actualPriceEur is < 0 or > MaximumAmountEur ? Result.Failure<ShoppingLine>(ShoppingErrors.AmountInvalid) : line;
	}

	/// <summary>
	/// Remembers the need of a line that is being removed.
	/// </summary>
	/// <param name="ingredientId">The ingredient the meals asked for.</param>
	/// <param name="removed">The line.</param>
	private void Dismiss(Guid ingredientId, ShoppingLine removed)
	{
		var earlier = Dismissed.FirstOrDefault(need => need.IngredientId == ingredientId && need.Unit == removed.Unit);
		var toBuy = (earlier?.ToBuy ?? 0) + removed.ShownToBuy;
		Dismissed = [.. Dismissed.Where(need => need != earlier), new DismissedNeed(ingredientId, removed.Unit, toBuy)];
	}

	/// <summary>
	/// Refuses changes after the trip.
	/// </summary>
	/// <returns>Success, or <c>Shopping.List.Closed</c>.</returns>
	private Result EnsureOpen() =>
		Status == ShoppingListStatus.Open ? Result.Success() : Result.Failure(ShoppingErrors.ListClosed, ResultExceptionType.Conflict);

	/// <summary>
	/// Counts a change of the content.
	/// </summary>
	/// <returns>Success.</returns>
	private Result Revise()
	{
		Revision++;
		Version++;
		return Result.Success();
	}

	/// <summary>
	/// Ends the trip.
	/// </summary>
	/// <param name="status">The end state.</param>
	/// <param name="now">The current time.</param>
	/// <returns>Success, or <c>Shopping.List.Closed</c>.</returns>
	private Result Close(ShoppingListStatus status, DateTimeOffset now)
	{
		var open = EnsureOpen();
		if (open.IsFailure)
		{
			return open;
		}

		Status = status;
		ClosedAtUtc = now;
		Version++;
		return Result.Success();
	}
	#endregion
}
