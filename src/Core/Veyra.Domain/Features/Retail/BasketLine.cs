namespace Veyra.Domain.Features.Retail;

using Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes one line of a basket to price.
/// </summary>
/// <param name="LineId">The line.</param>
/// <param name="IngredientId">The ingredient, or nothing for a free text line, which no price can match.</param>
/// <param name="Quantity">The amount to buy.</param>
/// <param name="Unit">The unit of the amount.</param>
/// <param name="GramsPerPiece">The weight of one piece, when known.</param>
public sealed record BasketLine(Guid LineId, Guid? IngredientId, decimal Quantity, QuantityUnit Unit, decimal? GramsPerPiece);
