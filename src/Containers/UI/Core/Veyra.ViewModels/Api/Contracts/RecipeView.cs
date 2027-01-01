namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows a whole recipe in the language of the person, with computed allergens and nutrition.
/// </summary>
/// <param name="Id">The recipe.</param>
/// <param name="IsCustom">Whether it is the person's own.</param>
/// <param name="Number">The version shown.</param>
/// <param name="Name">The recipe in the person's language.</param>
/// <param name="Cuisine">The cooking tradition.</param>
/// <param name="Servings">The servings the amounts make.</param>
/// <param name="MealKinds">The meals it suits.</param>
/// <param name="Lines">The ingredient amounts.</param>
/// <param name="Steps">The preparation.</param>
/// <param name="Equipment">What the kitchen needs.</param>
/// <param name="PrepMinutes">Preparation time.</param>
/// <param name="ActiveCookMinutes">Attended cooking time.</param>
/// <param name="PassiveCookMinutes">Unattended cooking time.</param>
/// <param name="CleaningMinutes">Cleaning time.</param>
/// <param name="StorageRules">How long it keeps.</param>
/// <param name="Allergens">The computed allergens.</param>
/// <param name="PerServing">The computed values of one serving.</param>
public sealed record RecipeView(
	Guid Id,
	bool IsCustom,
	int Number,
	string Name,
	Cuisine Cuisine,
	int Servings,
	IReadOnlyList<MealKind> MealKinds,
	IReadOnlyList<RecipeLineView> Lines,
	IReadOnlyList<RecipeStepView> Steps,
	IReadOnlyList<Equipment> Equipment,
	int PrepMinutes,
	int ActiveCookMinutes,
	int PassiveCookMinutes,
	int CleaningMinutes,
	IReadOnlyList<StorageRule> StorageRules,
	IReadOnlyList<Allergen> Allergens,
	Nutrients PerServing);
