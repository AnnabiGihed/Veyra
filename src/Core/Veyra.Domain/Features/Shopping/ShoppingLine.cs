namespace Veyra.Domain.Features.Shopping;

using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds one line of a shopping list. Its stable identifier survives a recomputation of the list.
/// </summary>
public sealed class ShoppingLine
{
	#region Constants
	/// <summary>
	/// The decimals of a shown or stocked amount.
	/// </summary>
	private const int ShownDecimals = 3;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the identifier of the stored row.
	/// </summary>
	public Guid Id { get; private set; }

	/// <summary>
	/// Gets the identifier clients use.
	/// </summary>
	public Guid StableId { get; private set; }

	/// <summary>
	/// Gets a value indicating whether the person added the line.
	/// </summary>
	public bool IsManual { get; private set; }

	/// <summary>
	/// Gets the ingredient.
	/// </summary>
	public Guid? IngredientId { get; private set; }

	/// <summary>
	/// Gets the ingredient the meals asked for, when the person chose a substitute.
	/// </summary>
	public Guid? ReplacedIngredientId { get; private set; }

	/// <summary>
	/// Gets the ingredient the line is computed from.
	/// </summary>
	public Guid? OriginIngredientId => ReplacedIngredientId ?? IngredientId;

	/// <summary>
	/// Gets the name shown.
	/// </summary>
	public string Name { get; private set; } = string.Empty;

	/// <summary>
	/// Gets the amount needed.
	/// </summary>
	public decimal Needed { get; private set; }

	/// <summary>
	/// Gets the amount the pantry covers.
	/// </summary>
	public decimal FromStock { get; private set; }

	/// <summary>
	/// Gets the amount to buy.
	/// </summary>
	public decimal ToBuy { get; private set; }

	/// <summary>
	/// Gets the need the person chose to leave out when they last set the amount: what the line showed as needed then,
	/// less the amount they chose; zero when they chose as much or more.
	/// </summary>
	public decimal GivenUp { get; private set; }

	/// <summary>
	/// Gets the unit of the amounts.
	/// </summary>
	public QuantityUnit Unit { get; private set; }

	/// <summary>
	/// Gets the product suggested.
	/// </summary>
	public Guid? ProductId { get; private set; }

	/// <summary>
	/// Gets the content of one pack in the unit of the line.
	/// </summary>
	public decimal? PackQuantity { get; private set; }

	/// <summary>
	/// Gets the number of packs.
	/// </summary>
	public int? Packs { get; private set; }

	/// <summary>
	/// Gets the aisle.
	/// </summary>
	public Aisle Aisle { get; private set; }

	/// <summary>
	/// Gets the ingredients that may replace this one.
	/// </summary>
	public IReadOnlyList<Guid> SubstituteIds { get; private set; } = [];

	/// <summary>
	/// Gets what the person chose on the line.
	/// </summary>
	public LineEdits Edits { get; private set; }

	/// <summary>
	/// Gets a value indicating whether the item is in the basket.
	/// </summary>
	public bool IsChecked { get; private set; }

	/// <summary>
	/// Gets when it was checked off.
	/// </summary>
	public DateTimeOffset? CheckedAtUtc { get; private set; }

	/// <summary>
	/// Gets the amount paid, when entered.
	/// </summary>
	public decimal? ActualPriceEur { get; private set; }

	/// <summary>
	/// Gets a value indicating whether the basket holds something for this line.
	/// </summary>
	public bool IsBought => IsChecked && Bought() > 0;

	/// <summary>
	/// Gets the amount the meals ask to buy, which differs from <see cref="ToBuy"/> when the person edited it.
	/// </summary>
	internal decimal ShownToBuy => Math.Max(0, Needed - FromStock);

	/// <summary>
	/// Gets the most need a line with an amount of the person's own stands for: that amount and what they chose to leave
	/// out. Need beyond it came afterwards and is still to be asked.
	/// </summary>
	internal decimal StandsFor => ToBuy + GivenUp;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="ShoppingLine"/> class for persistence.
	/// </summary>
	private ShoppingLine()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="ShoppingLine"/> class.
	/// </summary>
	/// <param name="draft">The computed line.</param>
	/// <param name="isManual">Whether the person added it.</param>
	internal ShoppingLine(LineDraft draft, bool isManual)
	{
		Id = Guid.CreateVersion7();
		StableId = Guid.CreateVersion7();
		IsManual = isManual;
		IngredientId = draft.IngredientId;
		Unit = draft.Unit;
		Apply(draft);
	}
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Gives what checking the line off puts in the basket: whole packs when the line has them, otherwise the amount asked.
	/// </summary>
	/// <returns>The amount in the unit of the line, to three decimals.</returns>
	public decimal Bought() => Math.Round(Packs is { } packs && PackQuantity is { } size ? packs * size : ToBuy, ShownDecimals);

	/// <summary>
	/// Gives the need a bought line covers: what was bought, and of the need shown beyond it at most what the person chose
	/// to leave out.
	/// </summary>
	/// <returns>The amount in the unit of the line.</returns>
	internal decimal Covers() => Math.Max(Bought(), Math.Min(ShownToBuy, Bought() + GivenUp));

	/// <summary>
	/// Checks whether the line holds a substitute the person may no longer have.
	/// </summary>
	/// <param name="refusedIds">The refused substitutes.</param>
	/// <returns><see langword="true"/> for a refused substitute.</returns>
	internal bool HoldsRefused(IReadOnlySet<Guid> refusedIds) =>
		ReplacedIngredientId is not null && IngredientId is { } chosen && refusedIds.Contains(chosen);

	/// <summary>
	/// Checks whether the line records a choice of a substitute that may still be used.
	/// </summary>
	/// <param name="refusedIds">The refused substitutes.</param>
	/// <returns><see langword="true"/> for an allowed substitute.</returns>
	internal bool TracesChoice(IReadOnlySet<Guid> refusedIds) => ReplacedIngredientId is not null && !HoldsRefused(refusedIds);

	/// <summary>
	/// Changes what a line with an edited amount shows as needed. The amount to buy stays.
	/// </summary>
	/// <param name="fromStock">The amount the pantry covers.</param>
	/// <param name="shown">The amount the meals ask to buy that this line stands for.</param>
	internal void Cover(decimal fromStock, decimal shown)
	{
		FromStock = fromStock;
		Needed = fromStock + shown;
	}

	/// <summary>
	/// Makes the line that asks for what a bought line no longer covers, keeping the substitute or product the person
	/// chose on the bought one.
	/// </summary>
	/// <param name="rest">The computed line reduced to what is still to buy.</param>
	/// <param name="refusedIds">Substitutes the person may no longer have.</param>
	/// <returns>The new line, not yet in the basket.</returns>
	internal ShoppingLine Remainder(LineDraft rest, IReadOnlySet<Guid> refusedIds)
	{
		var line = new ShoppingLine(rest, false);
		if (ReplacedIngredientId is null)
		{
			if (Edits.HasFlag(LineEdits.Product) && ProductId is { } product && PackQuantity is { } size)
			{
				line.Edit(null, new PackOption(product, null, size));
			}
		}
		else if (IngredientId is { } chosen && !refusedIds.Contains(chosen) && rest.SubstituteIds.Contains(chosen))
		{
			var suggested = ProductId is { } own && PackQuantity is { } content ? new PackChoice(own, content, 0) : null;
			line.Substitute(new LineReplacement(chosen, null, Name, suggested));
			line.Aisle = Aisle;
			line.Edits |= Edits & LineEdits.Product;
			line.Recount();
		}

		return line;
	}

	/// <summary>
	/// Checks whether an ingredient can be chosen for this line.
	/// </summary>
	/// <param name="ingredientId">The ingredient.</param>
	/// <returns><see langword="true"/> for an offered substitute other than the current ingredient.</returns>
	internal bool Offers(Guid ingredientId) => IngredientId is { } current && current != ingredientId && SubstituteIds.Contains(ingredientId);

	/// <summary>
	/// Checks whether a chosen substitute has to make way for the ingredient of the meals again.
	/// </summary>
	/// <param name="draft">The computed line.</param>
	/// <param name="refusedIds">Substitutes the person may no longer have.</param>
	/// <returns><see langword="true"/> when it is refused or no longer offered, and not bought.</returns>
	internal bool MustGiveUpSubstitute(LineDraft draft, IReadOnlySet<Guid> refusedIds) =>
		!IsBought
		&& ReplacedIngredientId is not null
		&& IngredientId is { } chosen
		&& (refusedIds.Contains(chosen) || !draft.SubstituteIds.Contains(chosen));

	/// <summary>
	/// Goes back to the computed ingredient. A chosen product belonged to the substitute, so it is given up with it.
	/// </summary>
	/// <param name="draft">The computed line.</param>
	internal void Restore(LineDraft draft)
	{
		Uncheck();
		Edits &= ~LineEdits.Product;
		ReplacedIngredientId = null;
		IngredientId = draft.IngredientId;
		Apply(draft);

		// The product shown belonged to the substitute too, which an amount of the person's own would otherwise keep.
		ProductId = draft.ProductId;
		PackQuantity = draft.PackQuantity;
		Recount();
	}

	/// <summary>
	/// Takes the substitute. The amounts stay, as a substitute is used in the same amount.
	/// </summary>
	/// <param name="replacement">The substitute.</param>
	internal void Substitute(LineReplacement replacement)
	{
		var current = IngredientId.GetValueOrDefault();
		var origin = ReplacedIngredientId ?? current;

		// The ingredient given up stays on offer, so that the choice can be undone.
		SubstituteIds = [.. SubstituteIds.Append(current).Where(id => id != replacement.IngredientId).Distinct()];
		ReplacedIngredientId = replacement.IngredientId == origin ? null : origin;
		IngredientId = replacement.IngredientId;
		Edits &= ~LineEdits.Product;
		Name = replacement.Name;
		Aisle = replacement.Details?.Aisle ?? Aisle;
		ProductId = replacement.Pack?.ProductId;
		PackQuantity = replacement.Pack?.Quantity;
		Packs = replacement.Pack?.Packs;
	}

	/// <summary>
	/// Takes the amount and pack the person chose.
	/// </summary>
	/// <param name="quantity">The amount to buy.</param>
	/// <param name="pack">The pack.</param>
	internal void Edit(decimal? quantity, PackOption? pack)
	{
		if (pack is not null)
		{
			ProductId = pack.ProductId;
			PackQuantity = pack.Quantity;
			Edits |= LineEdits.Product;
		}

		if (quantity is { } chosen)
		{
			GivenUp = IsManual ? 0 : Math.Max(0, ShownToBuy - chosen);
			ToBuy = chosen;
			Edits |= LineEdits.Quantity;
		}

		if (IsManual)
		{
			Needed = ToBuy;
		}

		Recount();
	}

	/// <summary>
	/// Takes over newly computed amounts. What the person chose stays; a larger amount to buy clears the check mark.
	/// </summary>
	/// <param name="draft">The computed line.</param>
	internal void Apply(LineDraft draft)
	{
		var toBuy = Edits.HasFlag(LineEdits.Quantity) ? ToBuy : draft.ToBuy;
		if (toBuy > ToBuy)
		{
			Uncheck();
		}

		Needed = draft.Needed;
		FromStock = draft.FromStock;
		ToBuy = toBuy;
		if (ReplacedIngredientId is not null)
		{
			// The person's substitute keeps its name and product; only the amounts follow the meals.
			SubstituteIds = [.. draft.SubstituteIds.Select(id => (Guid?)id).Prepend(draft.IngredientId).OfType<Guid>().Where(id => id != IngredientId).Distinct()];
		}
		else
		{
			Follow(draft);
		}

		Recount();
	}

	/// <summary>
	/// Keeps a line the person changed although no meal asks for it anymore.
	/// </summary>
	internal void DropDemand()
	{
		Needed = 0;
		FromStock = 0;
		ToBuy = Edits.HasFlag(LineEdits.Quantity) ? ToBuy : 0;
		Recount();
	}

	/// <summary>
	/// Puts the item in the basket with the amount the person saw when they did it. A line already in the basket keeps
	/// its amount and its day; only a newly named price replaces the recorded one. When the line now has another product,
	/// or the packs no longer fit its pack, both are dropped, so that only the amount seen counts.
	/// </summary>
	/// <param name="quantity">The amount to buy the person saw, in the unit of the line.</param>
	/// <param name="productId">The product they saw, or <see langword="null"/> without one.</param>
	/// <param name="packs">The number of packs they saw, when the line suggested a product.</param>
	/// <param name="actualPriceEur">The amount paid, or <see langword="null"/> to keep what is recorded.</param>
	/// <param name="now">When they did it.</param>
	/// <returns>A new line for what this one asked beyond what was bought, or nothing.</returns>
	internal ShoppingLine? Check(decimal quantity, Guid? productId, int? packs, decimal? actualPriceEur, DateTimeOffset now)
	{
		ActualPriceEur = actualPriceEur ?? ActualPriceEur;
		if (IsChecked)
		{
			return null;
		}

		var doesPackFit = productId == ProductId && packs == (PackQuantity is { } size && quantity > 0 ? PackChooser.Count(quantity, size) : null);
		var bought = doesPackFit && packs is { } count && PackQuantity is { } content ? count * content : quantity;
		var rest = ToBuy > bought ? SplitOff(Math.Round(ToBuy - bought, ShownDecimals)) : null;
		if (!doesPackFit)
		{
			ProductId = null;
			PackQuantity = null;
			Edits &= ~LineEdits.Product;
		}

		if (rest is not null)
		{
			Needed = FromStock + quantity;
		}

		ToBuy = quantity;
		Recount();
		IsChecked = true;
		CheckedAtUtc = now;
		return rest;
	}

	/// <summary>
	/// Takes the item out of the basket.
	/// </summary>
	internal void Uncheck()
	{
		IsChecked = false;
		CheckedAtUtc = null;
		ActualPriceEur = null;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Makes the line for a part of what this line asks that was not bought, with the same ingredient and choices.
	/// </summary>
	/// <param name="quantity">The amount still to buy.</param>
	/// <returns>The new line, not in the basket.</returns>
	private ShoppingLine SplitOff(decimal quantity)
	{
		var origin = OriginIngredientId;
		IReadOnlyList<Guid> substitutes = ReplacedIngredientId is not null && IngredientId is { } chosen ? [.. SubstituteIds.Append(chosen).Distinct()] : SubstituteIds;
		var draft = new LineDraft(
			IngredientId: origin,
			Name: Name,
			Needed: quantity,
			FromStock: 0,
			Unit: Unit,
			ProductId: ProductId,
			PackQuantity: PackQuantity,
			Packs: null,
			Aisle: Aisle,
			SubstituteIds: substitutes);
		var line = IsManual ? new ShoppingLine(draft, true) : Remainder(draft, new HashSet<Guid>());
		line.Recount();
		return line;
	}

	/// <summary>
	/// Takes the description of a computed line. The product and pack stay when the person chose them or the amount, so
	/// that the packs of their line do not come and go with what is computed beside it.
	/// </summary>
	/// <param name="draft">The computed line.</param>
	private void Follow(LineDraft draft)
	{
		Name = draft.Name;
		Aisle = draft.Aisle;
		SubstituteIds = draft.SubstituteIds;
		if ((Edits & (LineEdits.Product | LineEdits.Quantity)) == LineEdits.None)
		{
			ProductId = draft.ProductId;
			PackQuantity = draft.PackQuantity;
		}
	}

	/// <summary>
	/// Rounds the amount to buy up to whole packs.
	/// </summary>
	private void Recount() => Packs = PackQuantity is { } size && ToBuy > 0 ? PackChooser.Count(ToBuy, size) : null;
	#endregion
}
