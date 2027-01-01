namespace Veyra.Application.Features.Catalog.Browse;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names an ingredient.
/// </summary>
/// <param name="Id">The ingredient.</param>
/// <param name="Name">The name.</param>
public sealed record IngredientNameView(Guid Id, string Name);
