namespace Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says how many packs of which product to buy.
/// </summary>
/// <param name="ProductId">The product.</param>
/// <param name="Quantity">The content of one pack in the unit of the line.</param>
/// <param name="Packs">The number of packs, rounded up.</param>
public sealed record PackChoice(Guid ProductId, decimal Quantity, int Packs);
