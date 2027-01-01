namespace Veyra.Application.Features.Catalog.ChangeStatus;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Publishes or withdraws a shared entry.
/// </summary>
/// <param name="Kind">The kind of entry.</param>
/// <param name="Id">The entry.</param>
/// <param name="IsPublication">Publish when true, withdraw when false.</param>
public sealed record ChangeCatalogStatusCommand(CatalogKind Kind, Guid Id, bool IsPublication) : ICommand;
