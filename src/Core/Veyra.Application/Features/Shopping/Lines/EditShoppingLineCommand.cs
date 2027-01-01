namespace Veyra.Application.Features.Shopping.Lines;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Changes the amount to buy or the product of a line.
/// </summary>
/// <param name="Id">The list.</param>
/// <param name="StableId">The line.</param>
/// <param name="Quantity">The new amount to buy, in the unit of the line.</param>
/// <param name="ProductId">The product to buy.</param>
/// <param name="ExpectedVersion">The version of the list that was read.</param>
public sealed record EditShoppingLineCommand(Guid Id, Guid StableId, decimal? Quantity, Guid? ProductId, int ExpectedVersion) : ICommand<ShoppingListView>;
