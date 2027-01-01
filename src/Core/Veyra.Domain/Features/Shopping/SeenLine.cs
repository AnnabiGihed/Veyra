namespace Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds a line as the person saw it when they checked it off, because it may have changed by the time the
///              check arrives.
/// </summary>
/// <param name="IngredientId">The ingredient, or <see langword="null"/> for a line without one.</param>
/// <param name="ProductId">The suggested or chosen product, or <see langword="null"/> without one.</param>
/// <param name="Quantity">The amount to buy, in the unit of the line.</param>
/// <param name="Packs">The number of packs of the product, when there was one.</param>
public sealed record SeenLine(Guid? IngredientId, Guid? ProductId, decimal? Quantity, int? Packs);
