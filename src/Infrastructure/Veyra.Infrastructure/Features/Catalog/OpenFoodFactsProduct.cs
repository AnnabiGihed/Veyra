namespace Veyra.Infrastructure.Features.Catalog;

using System.Text.Json;
using Veyra.Domain.Features.Catalog;
using Veyra.Infrastructure.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Translates an Open Food Facts product into a food. Unknown values are never filled in.
/// </summary>
internal static class OpenFoodFactsProduct
{
	#region Constants
	/// <summary>
	/// The serving, in grams or millilitres, used when Open Food Facts gives none.
	/// </summary>
	private const decimal DefaultServing = 100;
	#endregion

	#region Fields
	/// <summary>
	/// The Open Food Facts allergen tags and the allergen each one means.
	/// </summary>
	private static readonly Dictionary<string, Allergen> Allergens = new(StringComparer.Ordinal)
	{
		["en:gluten"] = Allergen.Gluten,
		["en:crustaceans"] = Allergen.Crustaceans,
		["en:eggs"] = Allergen.Eggs,
		["en:fish"] = Allergen.Fish,
		["en:peanuts"] = Allergen.Peanuts,
		["en:soybeans"] = Allergen.Soybeans,
		["en:milk"] = Allergen.Milk,
		["en:nuts"] = Allergen.Nuts,
		["en:celery"] = Allergen.Celery,
		["en:mustard"] = Allergen.Mustard,
		["en:sesame-seeds"] = Allergen.Sesame,
		["en:sulphur-dioxide-and-sulphites"] = Allergen.Sulphites,
		["en:lupin"] = Allergen.Lupin,
		["en:molluscs"] = Allergen.Molluscs,
	};
	#endregion

	#region Public Methods
	/// <summary>
	/// Reads the food of a product.
	/// </summary>
	/// <param name="product">The product object.</param>
	/// <param name="barcode">The barcode asked for.</param>
	/// <param name="source">Where and when it was read.</param>
	/// <returns>The food, or nothing when a name or a nutrient is missing or impossible.</returns>
	public static FoodDetails? Read(JsonElement product, string barcode, ContentSource source)
	{
		var name = product.TextOf("product_name");
		if (string.IsNullOrWhiteSpace(name) || !product.TryGetProperty("nutriments", out var values) || values.ValueKind != JsonValueKind.Object || NutrientsOf(values) is not { } nutrients)
		{
			return null;
		}

		var brand = product.TextOf("brands")?.Split(',')[0].Trim();
		var serving = product.DecimalOf("serving_quantity") is { } given && given is > 0 and <= FoodDetails.MaximumServingSize
			? given
			: DefaultServing;
		var details = new FoodDetails(
			new LocalizedText(name.Trim()),
			brand is { Length: > 0 and <= FoodDetails.MaximumBrandLength } ? brand : null,
			barcode,
			nutrients,
			serving,
			MeasureUnit.Gram,
			AllergensOf(product),
			null,
			source);
		return details.IsValid ? details : null;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads the nutrients per 100 grams.
	/// </summary>
	/// <param name="values">The nutriments object.</param>
	/// <returns>The nutrients, or nothing when one is missing.</returns>
	private static Nutrients? NutrientsOf(JsonElement values)
	{
		string[] names = ["energy-kcal", "proteins", "carbohydrates", "sugars", "fat", "saturated-fat", "fiber", "salt"];
		var amounts = names.Select(name => values.DecimalOf(name + "_100g")).OfType<decimal>().ToList();
		return amounts.Count == names.Length
			? new Nutrients(amounts[0], amounts[1], amounts[2], amounts[3], amounts[4], amounts[5], amounts[6], amounts[7])
			: null;
	}

	/// <summary>
	/// Reads the declared allergens.
	/// </summary>
	/// <param name="product">The product object.</param>
	/// <returns>The allergens known to the application.</returns>
	private static List<Allergen> AllergensOf(JsonElement product)
	{
		List<Allergen> found = [];
		if (product.TryGetProperty("allergens_tags", out var tags) && tags.ValueKind == JsonValueKind.Array)
		{
			foreach (var tag in tags.EnumerateArray())
			{
				if (tag.ValueKind == JsonValueKind.String && Allergens.TryGetValue(tag.GetString() ?? string.Empty, out var allergen))
				{
					found.Add(allergen);
				}
			}
		}

		return found;
	}
	#endregion
}
