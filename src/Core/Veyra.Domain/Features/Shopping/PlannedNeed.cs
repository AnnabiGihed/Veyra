namespace Veyra.Domain.Features.Shopping;

using Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives what one planned meal needs of an ingredient on its day of cooking.
/// </summary>
/// <param name="IngredientId">The ingredient the meal asks for.</param>
/// <param name="Unit">The unit of the amount.</param>
/// <param name="Day">The local day of cooking.</param>
/// <param name="Quantity">The amount needed.</param>
public sealed record PlannedNeed(Guid IngredientId, QuantityUnit Unit, DateOnly Day, decimal Quantity);
