namespace Veyra.Domain.Features.Shopping;

using Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives what a pantry entry tells the estimate of what is left: its present amount, from the day that
///              amount was last set, and what was added to it on which day.
/// </summary>
/// <param name="Lot">The present amount.</param>
/// <param name="Additions">The amounts added over time.</param>
public sealed record PantryHolding(StockLot Lot, IReadOnlyList<StockAddition> Additions)
{
	#region Factory Methods
	/// <summary>
	/// Reads a pantry entry. Its amount counts from the local day it was created or last adjusted: meals before that day
	/// are taken to be reflected in it already.
	/// </summary>
	/// <param name="item">The entry, of a catalogue ingredient.</param>
	/// <param name="zone">The time zone of the person.</param>
	/// <returns>The holding, or nothing for an entry without a catalogue ingredient.</returns>
	public static PantryHolding? From(PantryItem item, TimeZoneInfo zone)
	{
		ArgumentNullException.ThrowIfNull(item);
		ArgumentNullException.ThrowIfNull(zone);
		if (item.IngredientId is not { } ingredient)
		{
			return null;
		}

		var changes = item.Adjustments
			.Select(change => (Day: DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(change.AtUtc, zone).DateTime), change.Delta))
			.ToList();
		var since = changes.Count == 0 ? DateOnly.MinValue : changes.Max(change => change.Day);
		return new PantryHolding(
			new StockLot(ingredient, item.Quantity, item.Unit, item.ExpiresOn, since),
			[.. changes.Where(change => change.Delta > 0).Select(change => new StockAddition(change.Day, change.Delta))]);
	}
	#endregion
}
