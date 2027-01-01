namespace Veyra.Domain.Features.Shopping;

using Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Identifies one computed need: an ingredient of the meals in one unit.
/// </summary>
/// <param name="IngredientId">The ingredient the meals asked for.</param>
/// <param name="Unit">The unit of the amounts.</param>
internal sealed record NeedKey(Guid? IngredientId, QuantityUnit Unit);
