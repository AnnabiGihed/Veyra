namespace Veyra.Domain.Features.Meals;

using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Offers one recipe version to the planner.
/// </summary>
/// <param name="Id">The recipe.</param>
/// <param name="Version">The version.</param>
/// <param name="IsOffered">Whether it may be newly planned; an older version only serves meals already planned with it.</param>
/// <param name="Content">The content.</param>
/// <param name="IsWithdrawn">Whether the recipe was withdrawn, so that no meal may keep it.</param>
public sealed record PlannerRecipe(Guid Id, int Version, bool IsOffered, RecipeContent Content, bool IsWithdrawn = false);
