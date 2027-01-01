namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries one version of a recipe; allergens and nutrition are never typed but computed from the lines.
/// </summary>
/// <param name="Name">The recipe name in each language.</param>
/// <param name="Cuisine">The cooking tradition.</param>
/// <param name="Servings">The servings the amounts make.</param>
/// <param name="MealKinds">The meals it suits.</param>
/// <param name="Lines">The ingredient amounts.</param>
/// <param name="Steps">The preparation.</param>
/// <param name="Equipment">What the kitchen needs.</param>
/// <param name="PrepMinutes">Preparation time.</param>
/// <param name="ActiveCookMinutes">Cooking time that needs attention.</param>
/// <param name="PassiveCookMinutes">Cooking time that does not.</param>
/// <param name="CleaningMinutes">Cleaning time.</param>
/// <param name="StorageRules">How long the dish keeps.</param>
public sealed record RecipeContent(
	LocalizedText Name,
	Cuisine Cuisine,
	int Servings,
	IReadOnlyList<MealKind> MealKinds,
	IReadOnlyList<RecipeLine> Lines,
	IReadOnlyList<RecipeStep> Steps,
	IReadOnlyList<Equipment> Equipment,
	int PrepMinutes,
	int ActiveCookMinutes,
	int PassiveCookMinutes,
	int CleaningMinutes,
	IReadOnlyList<StorageRule> StorageRules);
