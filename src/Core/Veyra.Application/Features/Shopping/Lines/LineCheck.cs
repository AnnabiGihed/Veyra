namespace Veyra.Application.Features.Shopping.Lines;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds a check-off, which also identifies a repeated submission.
/// </summary>
/// <param name="ListId">The list.</param>
/// <param name="StableId">The line.</param>
/// <param name="IsChecked">Whether the item is in the basket.</param>
/// <param name="ActualPriceEur">The amount paid.</param>
/// <param name="Quantity">The amount to buy the person saw, in the unit of the line; required when checking.</param>
/// <param name="Packs">The number of packs they saw, when the line suggested a product.</param>
/// <param name="IngredientId">The ingredient they saw; required when checking a line that has one.</param>
/// <param name="ProductId">The product they saw, when the line suggested one.</param>
public sealed record LineCheck(Guid ListId, Guid StableId, bool IsChecked, decimal? ActualPriceEur, decimal? Quantity, int? Packs, Guid? IngredientId, Guid? ProductId);
