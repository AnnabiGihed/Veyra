namespace Veyra.ApiService.Tests.Features.Catalog;

using Veyra.Domain.Features.Catalog;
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

		Assert.InRange(sample.Ingredients.Count, 35, 60);
		Assert.InRange(sample.Recipes.Count, 24, 40);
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
	#endregion
}
