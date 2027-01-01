namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the editable content of a recipe.
/// </summary>
/// <param name="Name">The name.</param>
/// <param name="Cuisine">The cuisine.</param>
/// <param name="Servings">The servings it makes.</param>
/// <param name="MealKinds">The meals it fits.</param>
/// <param name="Lines">The ingredients.</param>
/// <param name="Steps">The steps.</param>
/// <param name="Equipment">The equipment.</param>
/// <param name="PrepMinutes">Preparation time.</param>
/// <param name="ActiveCookMinutes">Cooking time that needs the cook.</param>
/// <param name="PassiveCookMinutes">Cooking time that runs alone.</param>
/// <param name="CleaningMinutes">Cleaning time.</param>
/// <param name="StorageRules">How long it keeps.</param>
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
