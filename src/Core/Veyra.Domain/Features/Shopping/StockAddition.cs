namespace Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives an amount the person added to a pantry entry, which may be food they had just bought.
/// </summary>
/// <param name="Day">The local day it was entered.</param>
/// <param name="Quantity">The amount added, in the unit of the entry.</param>
public sealed record StockAddition(DateOnly Day, decimal Quantity);
