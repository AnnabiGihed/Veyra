namespace Veyra.Application.Features.Shopping.CreateList;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Makes a list for a trip window.
/// </summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record CreateShoppingListCommand(DateOnly From, DateOnly To) : ICommand<ShoppingListView>;
