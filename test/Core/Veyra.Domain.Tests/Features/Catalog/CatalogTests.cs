namespace Veyra.Domain.Tests.Features.Catalog;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.FoodTracking;
using Veyra.Domain.Tests.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies barcodes, recipe versions, computed recipe values and frozen food entries.
/// </summary>
public sealed class CatalogTests
{
	#region Barcode Tests
	/// <summary>
	/// Only codes with a correct check digit are accepted.
	/// </summary>
	/// <param name="code">The code.</param>
	/// <param name="isValid">Whether it passes.</param>
	[Theory]
	[InlineData("4006381333932", false)]
	[InlineData("4006381333931", true)]
	[InlineData("96385074", true)]
	[InlineData("96385073", false)]
	[InlineData("12345", false)]
	[InlineData("40063813339x1", false)]
	public void Create_Barcode_ChecksTheDigit(string code, bool isValid) => Assert.Equal(isValid, Barcode.Create(code).IsSuccess);
	#endregion

	#region Recipe Tests
	/// <summary>
	/// Editing a published recipe starts a new version and leaves the published one as it was.
	/// </summary>
	[Fact]
	public void Edit_PublishedRecipe_AddsAVersion()
	{
		var content = MealExamples.Recipes[3].Content;
		var recipe = Recipe.Create(content, null).Value;
		recipe.Publish(content.AllIngredientIds().ToDictionary(id => id, _ => CatalogStatus.Published));

		recipe.Edit(content with { Servings = 4 });

		Assert.Equal((1, 2, 4), (recipe.CurrentNumber, recipe.Latest.Number, recipe.Latest.Content.Servings));
		Assert.Equal(2, recipe.Current?.Content.Servings);
	}

	/// <summary>
	/// A recipe with an unpublished ingredient is not published.
	/// </summary>
	[Fact]
	public void Publish_UnpublishedIngredient_Fails()
	{
		var content = MealExamples.Recipes[3].Content;
		var recipe = Recipe.Create(content, null).Value;

		var published = recipe.Publish(content.AllIngredientIds().ToDictionary(id => id, _ => CatalogStatus.Draft));

		Assert.Equal(CatalogErrors.IngredientUnpublished, published.Error);
	}

	/// <summary>
	/// Allergens and values per serving follow from the lines.
	/// </summary>
	[Fact]
	public void PerServing_Lines_AreComputed()
	{
		var content = MealExamples.Recipes[1].Content;

		var values = content.PerServing(content.Lines, MealExamples.Ingredients);

		Assert.Equal(400, values.Kcal);
		Assert.Equal([Allergen.Peanuts], RecipeContent.AllergensOf(content.Lines, MealExamples.Ingredients));
	}

	/// <summary>
	/// A shared food cannot be published without a source.
	/// </summary>
	[Fact]
	public void Publish_FoodWithoutSource_Fails()
	{
		var details = new FoodDetails(new LocalizedText("Bar"), null, null, Nutrients.Zero, 30, MeasureUnit.Gram, [], null, null);
		var food = Food.Create(details, null).Value;

		Assert.Equal(CatalogErrors.SourceRequired, food.Publish().Error);
	}
	#endregion

	#region Food Entry Tests
	/// <summary>
	/// A new amount is calculated from the frozen values.
	/// </summary>
	[Fact]
	public void ChangeQuantity_Entry_UsesTheSnapshot()
	{
		var snapshot = new FoodSnapshot(FoodSource.Food, Guid.CreateVersion7(), "Bread", MeasureUnit.Gram, Nutrients.Zero with { Kcal = 2.4m });
		var consumption = new Consumption(new DateOnly(2027, 1, 4), DateTimeOffset.UnixEpoch, MealKind.Lunch, 100);
		var entry = FoodEntry.Create(new AccountId(Guid.CreateVersion7()), snapshot, consumption).Value;

		entry.ChangeQuantity(50);

		Assert.Equal(120, entry.Total.Kcal);
	}
	#endregion
}
