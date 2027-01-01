namespace Veyra.Application.Features.Shopping.Lines;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Removes a line.
/// </summary>
/// <param name="Id">The list.</param>
/// <param name="StableId">The line.</param>
public sealed record RemoveShoppingLineCommand(Guid Id, Guid StableId) : ICommand;
