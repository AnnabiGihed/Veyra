namespace Veyra.Application.Features.Catalog.Seed;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Adds the shipped shops that are missing, so that people find theirs before staff add any.
/// </summary>
public sealed record SeedStoresCommand : ICommand;
