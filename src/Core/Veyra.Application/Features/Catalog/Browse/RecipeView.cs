namespace Veyra.Application.Features.Catalog.Browse;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows a whole recipe in the language of the person, with computed allergens and nutrition.
/// </summary>
/// <param name="Id">The recipe.</param>
/// <param name="IsCustom">Whether it is the person's own.</param>
/// <param name="Number">The version shown.</param>
/// <param name="Name">The name.</param>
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
	Nutrients PerServing)
{
	#region Factory Methods
	/// <summary>
	/// Shows the offered version of a recipe.
	/// </summary>
	/// <param name="recipe">The recipe.</param>
	/// <param name="ingredients">The ingredients.</param>
	/// <param name="language">The language.</param>
	/// <returns>The view.</returns>
	public static RecipeView From(Recipe recipe, IReadOnlyDictionary<Guid, IngredientDetails> ingredients, AppLanguage language)
	{
		ArgumentNullException.ThrowIfNull(recipe);
		ArgumentNullException.ThrowIfNull(ingredients);
		var version = recipe.Current ?? recipe.Latest;
		var content = version.Content;
		IngredientNameView Name(Guid id) => new(id, ingredients.TryGetValue(id, out var found) ? found.Name.For(language) : string.Empty);
		return new(
			recipe.Id.Value,
			recipe.OwnerAccountId is not null,
			version.Number,
			content.Name.For(language),
			content.Cuisine,
			content.Servings,
			content.MealKinds,
			[.. content.Lines.Select(line => new RecipeLineView(Name(line.IngredientId), line.Quantity, line.Unit, line.IsOptional, [.. line.SubstituteIds.Select(Name)]))],
			[.. content.Steps.Select(step => new RecipeStepView(step.Text.For(language), step.Minutes, step.IsActive))],
			content.Equipment,
			content.PrepMinutes,
			content.ActiveCookMinutes,
			content.PassiveCookMinutes,
			content.CleaningMinutes,
			content.StorageRules,
			RecipeContent.AllergensOf(content.Lines, ingredients),
			content.PerServing(content.Lines, ingredients).Rounded());
	}
	#endregion
}
