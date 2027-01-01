namespace Veyra.Application.Features.Catalog.Seed;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Fills an empty catalogue with sample content for development.
/// </summary>
public sealed record SeedCatalogCommand : ICommand;
