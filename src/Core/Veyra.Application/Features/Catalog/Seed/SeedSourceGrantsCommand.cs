namespace Veyra.Application.Features.Catalog.Seed;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Records the approval of the open price sources that staff have not decided on.
/// </summary>
public sealed record SeedSourceGrantsCommand : ICommand;
