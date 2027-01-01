namespace Veyra.Application.Features.Catalog.Seed;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the starter content Veyra ships with, so that suggestions work before staff add anything.
/// </summary>
/// <param name="Ingredients">The ingredients.</param>
/// <param name="Recipes">The recipes.</param>
/// <param name="Foods">The foods that can be logged.</param>
/// <param name="Products">The packs shops sell.</param>
/// <param name="Grants">The open price sources the owner approved.</param>
public sealed record SampleCatalog(
	IReadOnlyList<SampleIngredient> Ingredients,
	IReadOnlyList<SampleRecipe> Recipes,
	IReadOnlyList<SampleFood> Foods,
	IReadOnlyList<SampleProduct> Products,
	IReadOnlyList<SampleGrant> Grants);
