namespace Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes a stored quantity of one ingredient that planning may use.
/// </summary>
/// <param name="IngredientId">The ingredient.</param>
/// <param name="Quantity">The amount.</param>
/// <param name="Unit">The unit of the amount.</param>
/// <param name="ExpiresOn">The last day of use, when known.</param>
/// <param name="ValidFrom">The first day of use the quantity counts for, when it does not count for every day.</param>
public sealed record StockLot(Guid IngredientId, decimal Quantity, QuantityUnit Unit, DateOnly? ExpiresOn, DateOnly? ValidFrom = null);
