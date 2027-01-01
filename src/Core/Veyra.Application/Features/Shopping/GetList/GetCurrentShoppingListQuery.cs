namespace Veyra.Application.Features.Shopping.GetList;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks for the newest open list.
/// </summary>
public sealed record GetCurrentShoppingListQuery : IQuery<ShoppingListView>;
