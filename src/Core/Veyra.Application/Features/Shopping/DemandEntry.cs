namespace Veyra.Application.Features.Shopping;

using Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives an amount of an ingredient a planned meal needs.
/// </summary>
/// <param name="IngredientId">The ingredient.</param>
/// <param name="Quantity">The amount.</param>
/// <param name="Unit">The unit of the amount.</param>
/// <param name="UseOn">The day of cooking.</param>
/// <param name="SubstituteIds">Ingredients that may replace it.</param>
public sealed record DemandEntry(Guid IngredientId, decimal Quantity, QuantityUnit Unit, DateOnly UseOn, IReadOnlyList<Guid> SubstituteIds);
