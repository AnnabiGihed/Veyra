namespace Veyra.Application.Features.Catalog.DeleteCustom;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Deletes a custom food or recipe of the signed-in person; logged entries keep their snapshot.
/// </summary>
/// <param name="Kind">Food or recipe.</param>
/// <param name="Id">The entry.</param>
public sealed record DeleteCustomEntryCommand(CatalogKind Kind, Guid Id) : ICommand;
