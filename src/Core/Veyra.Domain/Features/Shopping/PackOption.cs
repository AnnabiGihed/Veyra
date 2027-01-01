namespace Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes a pack that could supply a line.
/// </summary>
/// <param name="ProductId">The product.</param>
/// <param name="ChainId">The chain of an own brand.</param>
/// <param name="Quantity">The content of the pack in the unit of the line.</param>
public sealed record PackOption(Guid ProductId, Guid? ChainId, decimal Quantity);
