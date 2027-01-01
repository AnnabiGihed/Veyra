namespace Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Brings the lines and the remembered removal of one need up to date with what is still to buy of it.
/// </summary>
internal sealed class NeedReconciliation
{
	#region Fields
	/// <summary>
	/// All lines of the list.
	/// </summary>
	private readonly List<ShoppingLine> lines;

	/// <summary>
	/// The computed line of the need; none when no coming meal asks for it.
	/// </summary>
	private readonly LineDraft? draft;

	/// <summary>
	/// The substitutes the person may no longer have.
	/// </summary>
	private readonly IReadOnlySet<Guid> refusedIds;

	/// <summary>
	/// The lines of the need with something in the basket.
	/// </summary>
	private readonly List<ShoppingLine> bought;

	/// <summary>
	/// The other lines of the need.
	/// </summary>
	private readonly List<ShoppingLine> open;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="NeedReconciliation"/> class. Lines not bought whose substitute is
	/// refused or no longer offered go back to the ingredient of the meals first.
	/// </summary>
	/// <param name="lines">All lines of the list; this need's open lines are changed in place.</param>
	/// <param name="key">The need.</param>
	/// <param name="drafts">The computed lines.</param>
	/// <param name="refusedIds">The substitutes the person may no longer have.</param>
	public NeedReconciliation(List<ShoppingLine> lines, NeedKey key, IReadOnlyList<LineDraft> drafts, IReadOnlySet<Guid> refusedIds)
	{
		this.lines = lines;
		this.refusedIds = refusedIds;
		draft = drafts.FirstOrDefault(candidate => new NeedKey(candidate.IngredientId, candidate.Unit) == key);
		var known = lines.Where(line => !line.IsManual && new NeedKey(line.OriginIngredientId, line.Unit) == key).ToList();
		RestoreSubstitutes(known);

		// A bought line is a record of what is in the basket; a checked line that holds nothing is computed again.
		bought = [.. known.Where(line => line.IsBought)];
		open = [.. known.Except(bought)];
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Updates the lines of the need. What the person removed is not asked again; only what is needed beyond it.
	/// </summary>
	/// <param name="removal">The remembered removal of the need, if any.</param>
	/// <returns>What is still remembered of the removal.</returns>
	public DismissedNeed? Apply(DismissedNeed? removal)
	{
		var rest = draft?.ToBuy ?? 0;
		var edited = open.Where(line => line.Edits.HasFlag(LineEdits.Quantity)).ToList();
		if (open is [var only] && edited.Count == 1 && rest - (Remember(removal, rest)?.ToBuy ?? 0) <= only.StandsFor)
		{
			var kept = Remember(removal, rest);
			Update(only, rest - (kept?.ToBuy ?? 0));
			return kept;
		}

		var uncovered = Math.Max(0, rest - edited.Sum(line => line.StandsFor));
		var remembered = Remember(removal, uncovered);
		var ask = uncovered - (remembered?.ToBuy ?? 0);
		var asking = Keep(open.Except(edited), ask, edited.Count == 0);
		Cover(edited, rest, asking is null && ask == 0);
		if (asking is not null)
		{
			Update(asking, ask);
		}
		else if (NeedsLine(remembered, ask, edited.Count))
		{
			Add(ask);
		}

		return remembered;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Lowers a removal when less than it would be asked, and forgets it once no coming meal asks for the need.
	/// </summary>
	/// <param name="removal">The remembered removal.</param>
	/// <param name="uncovered">What would be asked without it.</param>
	/// <returns>What is left of it.</returns>
	private DismissedNeed? Remember(DismissedNeed? removal, decimal uncovered) =>
		removal is null || draft is null ? null : removal with { ToBuy = Math.Min(removal.ToBuy, uncovered) };

	/// <summary>
	/// Decides whether a new line is due: something is asked, or the pantry covers a need nothing else shows.
	/// </summary>
	/// <param name="remembered">What is left of a removal.</param>
	/// <param name="ask">What the new line would ask.</param>
	/// <param name="editedLines">The number of lines with an edited amount.</param>
	/// <returns><see langword="true"/> when a line is to be added.</returns>
	private bool NeedsLine(DismissedNeed? remembered, decimal ask, int editedLines)
	{
		if (draft is null)
		{
			return false;
		}

		return ask > 0 || (remembered is null && bought.Count == 0 && editedLines == 0 && draft.FromPurchases == 0);
	}

	/// <summary>
	/// Gives lines that lost their substitute back the ingredient of the meals.
	/// </summary>
	/// <param name="known">The lines of the need.</param>
	private void RestoreSubstitutes(List<ShoppingLine> known)
	{
		if (draft is null)
		{
			return;
		}

		foreach (var line in known.Where(line => line.MustGiveUpSubstitute(draft, refusedIds)))
		{
			line.Restore(draft);
		}
	}

	/// <summary>
	/// Keeps one line without an edited amount, preferring one with a chosen substitute or product, and removes the
	/// others. A line that would ask for nothing stays only when it is all there is of a need, or of a substitute choice.
	/// </summary>
	/// <param name="unedited">The open lines without an edited amount.</param>
	/// <param name="ask">What the kept line would ask.</param>
	/// <param name="hasNoEditedLine">Whether no open line has an edited amount.</param>
	/// <returns>The line kept, if any.</returns>
	private ShoppingLine? Keep(IEnumerable<ShoppingLine> unedited, decimal ask, bool hasNoEditedLine)
	{
		var candidates = unedited.ToList();
		var preferred = candidates
			.OrderByDescending(line => line.ReplacedIngredientId is not null)
			.ThenByDescending(line => line.Edits.HasFlag(LineEdits.Product))
			.FirstOrDefault();
		var isAlone = hasNoEditedLine && bought.Count == 0;
		var isKept = preferred is not null && (ask > 0 || (isAlone && (draft is not null || preferred.TracesChoice(refusedIds))));
		var kept = isKept ? preferred : null;
		lines.RemoveAll(line => line != kept && candidates.Contains(line));
		return kept;
	}

	/// <summary>
	/// Lets the lines with an edited amount cover the need they stand for, as far as there is need.
	/// </summary>
	/// <param name="edited">The open lines with an edited amount.</param>
	/// <param name="rest">What is still to buy of the need.</param>
	/// <param name="isPantryShown">Whether these lines have to show the pantry amount, as no other line does.</param>
	private void Cover(List<ShoppingLine> edited, decimal rest, bool isPantryShown)
	{
		var fromStock = isPantryShown ? draft?.FromStock ?? 0 : 0;
		foreach (var line in edited)
		{
			var covered = Math.Min(line.StandsFor, rest);
			line.Cover(fromStock, covered);
			rest -= covered;
			fromStock = 0;
		}
	}

	/// <summary>
	/// Reduces the computed line to what one line asks.
	/// </summary>
	/// <param name="current">The computed line.</param>
	/// <param name="ask">The amount to buy.</param>
	/// <returns>The reduced computed line.</returns>
	private static LineDraft Reduced(LineDraft current, decimal ask) =>
		current with { Needed = current.FromStock + ask, FromPurchases = 0 };

	/// <summary>
	/// Puts the new amounts on a line.
	/// </summary>
	/// <param name="line">The line.</param>
	/// <param name="ask">The amount it has to ask.</param>
	private void Update(ShoppingLine line, decimal ask)
	{
		if (draft is null)
		{
			line.DropDemand();
			return;
		}

		line.Apply(Reduced(draft, ask));
	}

	/// <summary>
	/// Adds the line that asks for the need, after a bought one when there is one.
	/// </summary>
	/// <param name="ask">The amount to buy.</param>
	private void Add(decimal ask)
	{
		if (draft is null)
		{
			return;
		}

		var rest = Reduced(draft, ask);
		var template = bought.LastOrDefault(line => !line.HoldsRefused(refusedIds)) ?? bought.LastOrDefault();
		lines.Add(template is null ? new ShoppingLine(rest, false) : template.Remainder(rest, refusedIds));
	}
	#endregion
}
