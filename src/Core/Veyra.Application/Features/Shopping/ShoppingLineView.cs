namespace Veyra.Application.Features.Shopping;

using Veyra.Application.Features.Catalog.Browse;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows one line of a list.
/// </summary>
/// <param name="StableId">The identifier that survives recomputation.</param>
/// <param name="IsManual">Whether the person added it.</param>
/// <param name="IngredientId">The ingredient.</param>
/// <param name="Name">The name shown.</param>
/// <param name="Needed">The amount needed.</param>
/// <param name="FromStock">The amount the pantry covers.</param>
/// <param name="ToBuy">The amount to buy.</param>
/// <param name="Unit">The unit of the amounts.</param>
/// <param name="ProductId">The product suggested.</param>
/// <param name="ProductName">Its name.</param>
/// <param name="PackQuantity">The content of one pack.</param>
/// <param name="Packs">The number of packs.</param>
/// <param name="Aisle">Where a shop keeps it.</param>
/// <param name="Substitutes">Ingredients that may replace it.</param>
/// <param name="IsChecked">Whether it is in the basket.</param>
/// <param name="ActualPriceEur">The amount paid.</param>
/// <param name="ReplacedIngredient">The ingredient the meals asked for, when the person chose a substitute.</param>
/// <param name="IsNoLongerAllowed">Whether the ingredient of the line breaks a rule of the person or was withdrawn.</param>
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
	IngredientNameView? ReplacedIngredient,
	bool IsNoLongerAllowed);
