namespace Veyra.Application.Features.Pantry.DeleteItem;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Deletes a stored item.
/// </summary>
/// <param name="Id">The item.</param>
public sealed record DeletePantryItemCommand(Guid Id) : ICommand;
