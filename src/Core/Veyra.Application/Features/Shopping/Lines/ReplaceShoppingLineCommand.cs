namespace Veyra.Application.Features.Shopping.Lines;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Replaces the ingredient of a line with one of the substitutes the line offers.
/// </summary>
/// <param name="Id">The list.</param>
/// <param name="StableId">The line.</param>
/// <param name="IngredientId">The substitute.</param>
/// <param name="ExpectedVersion">The version of the list that was read.</param>
public sealed record ReplaceShoppingLineCommand(Guid Id, Guid StableId, Guid IngredientId, int ExpectedVersion) : ICommand<ShoppingListView>;
