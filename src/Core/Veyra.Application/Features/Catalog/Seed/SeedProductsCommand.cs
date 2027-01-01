namespace Veyra.Application.Features.Catalog.Seed;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Adds the shipped packs that are missing, once their ingredients are stored.
/// </summary>
public sealed record SeedProductsCommand : ICommand;
