namespace Veyra.Application.Features.Catalog.Browse;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows a recipe in a list.
/// </summary>
/// <param name="Id">The recipe.</param>
/// <param name="IsCustom">Whether it is the person's own.</param>
/// <param name="Name">The name.</param>
/// <param name="Cuisine">The cooking tradition.</param>
/// <param name="MealKinds">The meals it suits.</param>
/// <param name="AttendedMinutes">Minutes at the stove.</param>
/// <param name="Allergens">The computed allergens.</param>
/// <param name="KcalPerServing">Energy of one serving.</param>
public sealed record RecipeSummaryView(
	Guid Id,
	bool IsCustom,
	string Name,
	Cuisine Cuisine,
	IReadOnlyList<MealKind> MealKinds,
	int AttendedMinutes,
	IReadOnlyList<Allergen> Allergens,
	decimal KcalPerServing)
{
	#region Factory Methods
	/// <summary>
	/// Shows the offered version of a recipe.
	/// </summary>
	/// <param name="recipe">The recipe.</param>
	/// <param name="ingredients">The ingredients.</param>
	/// <param name="language">The language.</param>
	/// <returns>The summary.</returns>
	public static RecipeSummaryView From(Recipe recipe, IReadOnlyDictionary<Guid, IngredientDetails> ingredients, AppLanguage language)
	{
		ArgumentNullException.ThrowIfNull(recipe);
		var content = (recipe.Current ?? recipe.Latest).Content;
		return new(
			recipe.Id.Value,
			recipe.OwnerAccountId is not null,
			content.Name.For(language),
			content.Cuisine,
			content.MealKinds,
			content.AttendedMinutes,
			RecipeContent.AllergensOf(content.Lines, ingredients),
			content.PerServing(content.Lines, ingredients).Rounded().Kcal);
	}
	#endregion
}
