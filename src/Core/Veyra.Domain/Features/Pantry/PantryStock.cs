namespace Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Allocates stored quantities to needs, the earliest expiry first, without using anything twice.
/// </summary>
public sealed class PantryStock
{
	#region Fields
	/// <summary>
	/// The lots.
	/// </summary>
	private readonly List<StockLot> lots;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="PantryStock"/> class.
	/// </summary>
	/// <param name="stock">The stored quantities.</param>
	public PantryStock(IEnumerable<StockLot> stock)
	{
		ArgumentNullException.ThrowIfNull(stock);
		lots = [.. stock.Where(lot => lot.Quantity > 0).OrderBy(lot => lot.ExpiresOn ?? DateOnly.MaxValue)];
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Gives a separate stock with the same remaining quantities, to try an allocation on.
	/// </summary>
	/// <returns>The copy.</returns>
	public PantryStock Copy() => new(lots);

	/// <summary>
	/// Takes up to a needed amount from the lots that are there on the day of use and have not expired by then.
	/// </summary>
	/// <param name="ingredientId">The ingredient.</param>
	/// <param name="needed">The amount needed.</param>
	/// <param name="unit">The unit of the amount.</param>
	/// <param name="useOn">The day of use.</param>
	/// <param name="gramsPerPiece">The weight of one piece, when known.</param>
	/// <returns>The amount taken, in the unit of the need. Lots in a unit that does not fit stay untouched.</returns>
	public decimal Take(Guid ingredientId, decimal needed, QuantityUnit unit, DateOnly useOn, decimal? gramsPerPiece)
	{
		decimal taken = 0;
		for (var index = 0; index < lots.Count && taken < needed; index++)
		{
			var lot = lots[index];
			if (lot.IngredientId != ingredientId || lot.ExpiresOn < useOn || lot.ValidFrom > useOn)
			{
				continue;
			}

			var available = UnitConverter.Convert(lot.Quantity, lot.Unit, unit, gramsPerPiece);
			if (available.IsFailure || available.Value <= 0)
			{
				continue;
			}

			var used = Math.Min(available.Value, needed - taken);
			taken += used;
			lots[index] = lot with { Quantity = lot.Quantity * (available.Value - used) / available.Value };
		}

		return taken;
	}
	#endregion
}
