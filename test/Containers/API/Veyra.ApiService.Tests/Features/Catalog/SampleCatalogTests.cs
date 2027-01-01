namespace Veyra.ApiService.Tests.Features.Catalog;

using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Pantry;
using Veyra.Infrastructure.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that the shipped sample catalogue is complete and consistent.
/// </summary>
public sealed class SampleCatalogTests
{
	#region Content Tests
	/// <summary>
	/// The allergens of the ingredients where a mistake would hurt are written out by hand.
	/// </summary>
	/// <param name="key">The ingredient.</param>
	/// <param name="expected">Its allergens, in the order of the enumeration.</param>
	[Theory]
	[InlineData("tamari", "Celery,Soybeans")]
	[InlineData("soysauce", "Gluten,Soybeans")]
	[InlineData("curry", "Celery,Mustard")]
	[InlineData("cumin", "")]
	[InlineData("coconutmilk", "Sulphites")]
	[InlineData("bread", "Gluten,Soybeans")]
	[InlineData("peanutbutter", "Peanuts")]
	[InlineData("couscous", "Gluten")]
	[InlineData("bulgur", "Gluten")]
	[InlineData("noodles", "")]
	[InlineData("tuna", "Fish")]
	[InlineData("shrimp", "Crustaceans,Sulphites")]
	[InlineData("almonds", "Nuts")]
	[InlineData("mustard", "Mustard,Sulphites")]
	[InlineData("gouda", "Milk")]
	[InlineData("butter", "Milk")]
	[InlineData("quark", "Milk")]
	public void Read_Sample_DeclaresTheExpectedAllergens(string key, string expected)
	{
		var ingredient = new EmbeddedCatalogSampleSource().Read().Ingredients.Single(item => string.Equals(item.Key, key, StringComparison.Ordinal));

		Assert.Equal(expected, string.Join(',', ingredient.Details.Allergens.Select(allergen => allergen.ToString()).Order(StringComparer.Ordinal)));
	}

	/// <summary>
	/// Every ingredient and recipe of the sample passes the domain rules and can be published.
	/// </summary>
	[Fact]
	public void Read_Sample_IsPublishable()
	{
		var sample = new EmbeddedCatalogSampleSource().Read();
		var ids = sample.Ingredients.ToDictionary(item => item.Key, _ => Guid.CreateVersion7(), StringComparer.Ordinal);
		var ingredients = sample.Ingredients.ToDictionary(item => ids[item.Key], item => item.Details);

		Assert.InRange(sample.Ingredients.Count, 70, 100);
		Assert.InRange(sample.Recipes.Count, 60, 100);
		Assert.All(sample.Ingredients, item => Assert.True(item.Details.IsValid && item.Details.Source is not null, item.Key));
		Assert.All(sample.Recipes, item =>
		{
			var content = item.Content with
			{
				Lines = [.. item.Lines.Select(line => new RecipeLine(ids[line.Ingredient], line.Quantity, line.Unit, line.IsOptional, [.. line.Substitutes.Select(key => ids[key])]))],
			};
			Assert.True(content.IsValid && content.CanBeMeasured(ingredients), content.Name.En);
		});
	}

	/// <summary>
	/// The preparation reads in every language of the app, not only in English.
	/// </summary>
	[Fact]
	public void Read_Steps_AreTranslated() =>
		Assert.All(new EmbeddedCatalogSampleSource().Read().Recipes, recipe =>
		{
			Assert.NotEmpty(recipe.Content.Steps);
			Assert.All(recipe.Content.Steps, step => Assert.False(string.IsNullOrWhiteSpace(step.Text.Fr) || string.IsNullOrWhiteSpace(step.Text.Nl), $"{recipe.Key}: {step.Text.En}"));
		});

	/// <summary>
	/// Every breakfast, lunch, dinner and snack leaves a choice, so that a week does not repeat itself.
	/// </summary>
	/// <param name="meal">The meal.</param>
	[Theory]
	[InlineData(MealKind.Breakfast)]
	[InlineData(MealKind.Lunch)]
	[InlineData(MealKind.Dinner)]
	[InlineData(MealKind.Snack)]
	public void Read_Recipes_OfferAWeekOfEveryMeal(MealKind meal) =>
		Assert.InRange(new EmbeddedCatalogSampleSource().Read().Recipes.Count(recipe => recipe.Content.MealKinds.Contains(meal)), 7, int.MaxValue);

	/// <summary>
	/// Every food can be stored under a key of its own.
	/// </summary>
	[Fact]
	public void Read_Foods_AreValidAndUnique()
	{
		var foods = new EmbeddedCatalogSampleSource().Read().Foods;

		Assert.All(foods, food => Assert.True(food.Details is { IsValid: true, Source: not null }, food.Key));
		Assert.Equal(foods.Count, foods.Select(food => food.Key).Distinct(StringComparer.Ordinal).Count());
		Assert.Equal(foods.Count, foods.Select(food => food.Details.Name.En).Distinct(StringComparer.OrdinalIgnoreCase).Count());
	}

	/// <summary>
	/// Every pack has a valid barcode of its own and holds a shipped ingredient, in a unit a shopping list can count.
	/// </summary>
	[Fact]
	public void Read_Products_AreValidAndMatchAnIngredient()
	{
		var sample = new EmbeddedCatalogSampleSource().Read();
		var ingredients = sample.Ingredients.ToDictionary(item => item.Key, item => item.Details, StringComparer.Ordinal);

		Assert.All(sample.Products, product =>
		{
			Assert.True(product.Details is { IsValid: true, Barcode: not null }, product.Details.Name);
			var unit = ingredients[product.Ingredient].Unit == MeasureUnit.Gram ? QuantityUnit.Gram : QuantityUnit.Millilitre;
			Assert.True(UnitConverter.Convert(product.Details.PackQuantity, product.Details.PackUnit, unit, ingredients[product.Ingredient].GramsPerPiece).IsSuccess, product.Details.Name);
		});
		Assert.Equal(sample.Products.Count, sample.Products.Select(product => product.Details.Barcode).Distinct(StringComparer.Ordinal).Count());
	}
	#endregion
}
