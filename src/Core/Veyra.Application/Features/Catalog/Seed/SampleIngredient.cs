namespace Veyra.Application.Features.Catalog.Seed;

using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes a sample ingredient.
/// </summary>
/// <param name="Key">The name sample recipes refer to.</param>
/// <param name="Details">The details.</param>
public sealed record SampleIngredient(string Key, IngredientDetails Details);
