namespace Veyra.Domain.Features.Shopping;

using Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Remembers a computed line the person removed, so that a recomputation asks only what is needed beyond
///              it. Stored with its list.
/// </summary>
/// <param name="IngredientId">The ingredient the meals asked for.</param>
/// <param name="Unit">The unit of the line.</param>
/// <param name="ToBuy">The amount to buy that was removed, in that unit. It shrinks when less than it would be asked.</param>
public sealed record DismissedNeed(Guid IngredientId, QuantityUnit Unit, decimal ToBuy);
