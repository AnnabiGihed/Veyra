namespace Veyra.Application.Features.Catalog.Seed;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Adds the shipped ingredients, recipes and foods that are missing; it never changes or restores existing ones.
/// </summary>
public sealed record SeedCatalogCommand : ICommand;
