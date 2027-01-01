namespace Veyra.Domain.Features.Shopping;

using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes a line as computed from the meals and the pantry.
/// </summary>
/// <param name="IngredientId">The ingredient, or nothing for free text.</param>
/// <param name="Name">The name shown.</param>
/// <param name="Needed">The amount the meals need.</param>
/// <param name="FromStock">The amount the pantry covers.</param>
/// <param name="Unit">The unit of the amounts.</param>
/// <param name="ProductId">The product suggested.</param>
/// <param name="PackQuantity">The content of one suggested pack in the unit of the line.</param>
/// <param name="Packs">The number of packs, rounded up.</param>
/// <param name="Aisle">Where a shop keeps it.</param>
/// <param name="SubstituteIds">Ingredients that may replace it.</param>
public sealed record LineDraft(
	Guid? IngredientId,
	string Name,
	decimal Needed,
	decimal FromStock,
	QuantityUnit Unit,
	Guid? ProductId,
	decimal? PackQuantity,
	int? Packs,
	Aisle Aisle,
	IReadOnlyList<Guid> SubstituteIds)
{
	#region Properties
	/// <summary>
	/// Gets the amount that lines already bought cover.
	/// </summary>
	public decimal FromPurchases { get; init; }

	/// <summary>
	/// Gets the amount still to buy.
	/// </summary>
	public decimal ToBuy => Math.Max(0, Needed - FromStock - FromPurchases);
	#endregion
}
