namespace Veyra.Domain.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records that one ingredient takes the place of another.
/// </summary>
/// <param name="IngredientId">The ingredient of the recipe.</param>
/// <param name="ReplacementId">The ingredient used instead.</param>
public sealed record IngredientSubstitution(Guid IngredientId, Guid ReplacementId);
