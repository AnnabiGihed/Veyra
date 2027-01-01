namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the computed values of a published recipe.
/// </summary>
/// <param name="Number">The number of the published content.</param>
/// <param name="PerServing">The computed values of one serving.</param>
/// <param name="Allergens">The computed allergens.</param>
public sealed record PublishedRecipeView(
	int Number,
	Nutrients PerServing,
	IReadOnlyList<Allergen> Allergens);
