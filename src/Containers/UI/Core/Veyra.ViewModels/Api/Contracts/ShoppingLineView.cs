namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows one line of a list.
/// </summary>
/// <param name="StableId">The identifier that survives recomputation.</param>
/// <param name="IsManual">Whether the person added it.</param>
/// <param name="IngredientId">The ingredient to buy, or <see langword="null"/> for a line typed by hand.</param>
/// <param name="Name">The name shown.</param>
/// <param name="Needed">The amount needed.</param>
/// <param name="FromStock">The amount the pantry covers.</param>
/// <param name="ToBuy">The amount to buy.</param>
/// <param name="Unit">The unit of the amounts.</param>
/// <param name="ProductId">The product suggested.</param>
/// <param name="ProductName">The text shown on the line.</param>
/// <param name="PackQuantity">The content of one pack.</param>
/// <param name="Packs">The number of packs.</param>
/// <param name="Aisle">Where a shop keeps it.</param>
/// <param name="Substitutes">Ingredients that may replace it.</param>
/// <param name="IsChecked">Whether it is in the basket.</param>
/// <param name="ActualPriceEur">The amount paid.</param>
/// <param name="ReplacedIngredient">
/// What the line asked for before the person chose a substitute, so that the choice can be undone;
/// <see langword="null"/> when nothing was replaced.
/// </param>
/// <param name="IsNoLongerAllowed">
/// Whether the ingredient now breaks a rule of the person, such as a new allergy, or was withdrawn. The line stays on the
/// list, so the screen has to warn against buying it.
/// </param>
public sealed record ShoppingLineView(
	Guid StableId,
	bool IsManual,
	Guid? IngredientId,
	string Name,
	decimal Needed,
	decimal FromStock,
	decimal ToBuy,
	QuantityUnit Unit,
	Guid? ProductId,
	string? ProductName,
	decimal? PackQuantity,
	int? Packs,
	Aisle Aisle,
	IReadOnlyList<IngredientNameView> Substitutes,
	bool IsChecked,
	decimal? ActualPriceEur,
	IngredientNameView? ReplacedIngredient = null,
	bool IsNoLongerAllowed = false);
