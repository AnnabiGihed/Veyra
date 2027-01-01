namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a recipe.
/// </summary>
/// <param name="Content">The recipe.</param>
/// <param name="ExpectedVersion">The version that was read, for a change.</param>
public sealed record SaveRecipeRequest(
	RecipeContent Content,
	int? ExpectedVersion);
