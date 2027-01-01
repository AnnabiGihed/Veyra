namespace Veyra.Application.Features.Shopping.Regenerate;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Computes the lines of a list again.
/// </summary>
/// <param name="Id">The list.</param>
/// <param name="ExpectedVersion">The version that was read.</param>
public sealed record RegenerateShoppingListCommand(Guid Id, int ExpectedVersion) : ICommand<ShoppingListView>;
