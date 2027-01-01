namespace Veyra.Application.Features.Supplements.ArchiveSupplement;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stops tracking an item; its history stays.
/// </summary>
/// <param name="Id">The item.</param>
public sealed record ArchiveSupplementCommand(
	Guid Id) : ICommand;
