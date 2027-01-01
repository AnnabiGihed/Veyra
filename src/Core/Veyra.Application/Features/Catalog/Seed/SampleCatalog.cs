namespace Veyra.Application.Features.Catalog.Seed;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the development sample catalogue.
/// </summary>
/// <param name="Ingredients">The ingredients.</param>
/// <param name="Recipes">The recipes.</param>
public sealed record SampleCatalog(IReadOnlyList<SampleIngredient> Ingredients, IReadOnlyList<SampleRecipe> Recipes);
