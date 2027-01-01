namespace Veyra.Domain.Features.Shopping;

using Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives what a bought line that is not in the pantry yet holds.
/// </summary>
/// <param name="NeedIngredientId">The ingredient of the meals the purchase serves.</param>
/// <param name="IngredientId">The ingredient bought, which differs for a substitute.</param>
/// <param name="Quantity">The amount covered.</param>
/// <param name="Unit">The unit of the amount.</param>
/// <param name="Day">The local day of the purchase.</param>
public sealed record PurchasedStock(Guid NeedIngredientId, Guid IngredientId, decimal Quantity, QuantityUnit Unit, DateOnly Day);
