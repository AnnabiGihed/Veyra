namespace Veyra.Application.Features.Shopping.Lines;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks a line off once, however often the same operation is submitted.
/// </summary>
/// <param name="Check">The check-off.</param>
/// <param name="OperationId">The identifier the caller made for this write.</param>
/// <param name="RecordedAtUtc">When the caller recorded it.</param>
public sealed record CheckShoppingLineCommand(LineCheck Check, Guid OperationId, DateTimeOffset RecordedAtUtc) : ICommand<ShoppingListView>;
