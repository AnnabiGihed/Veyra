namespace Veyra.Application.Features.Catalog.Seed;

using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes a sample recipe.
/// </summary>
/// <param name="Content">The recipe without its lines.</param>
/// <param name="Lines">The lines by ingredient key.</param>
public sealed record SampleRecipe(RecipeContent Content, IReadOnlyList<SampleLine> Lines);
