namespace Veyra.Domain.Features.Health;

using System.Globalization;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The closed vocabulary of guidance exclusions. Free text could silently miss a food, so a term either
///               resolves here or is refused.
/// </summary>
public static class GuidanceVocabulary
{
	#region Static Instances
	/// <summary>
	/// Gets every entry. An allergen and a food group that mean the same are one entry, so that either excludes both.
	/// </summary>
	public static IReadOnlyList<GuidanceExclusionEntry> Entries { get; } =
	[
		Entry("Gluten", [Allergen.Gluten], [], "wheat gluten", "blé", "ble", "tarwe", "wheat"),
		Entry("Milk", [Allergen.Milk], [FoodGroup.Dairy], "lait", "melk"),
		Entry("Dairy", [Allergen.Milk], [FoodGroup.Dairy], "lactose", "milk products", "dairy products", "produits laitiers", "laitages", "laitage", "zuivel", "zuivelproducten"),
		Entry("Eggs", [Allergen.Eggs], [FoodGroup.Egg], "œufs", "oeufs", "eieren"),
		Entry("Egg", [Allergen.Eggs], [FoodGroup.Egg], "œuf", "oeuf", "ei"),
		Entry("Fish", [Allergen.Fish], [FoodGroup.Fish], "poisson", "vis"),
		Entry("Crustaceans", [Allergen.Crustaceans], [FoodGroup.Shellfish], "crustacés", "crustaces", "schaaldieren"),
		Entry("Molluscs", [Allergen.Molluscs], [FoodGroup.Shellfish], "mollusks", "mollusques", "weekdieren"),
		Entry("Shellfish", [Allergen.Crustaceans, Allergen.Molluscs], [FoodGroup.Shellfish], "seafood", "fruits de mer", "schelpdieren"),
		Entry("Peanuts", [Allergen.Peanuts], [], "peanut", "arachides", "arachide", "cacahuètes", "cacahuetes", "pinda", "pinda's", "pindas", "aardnoten"),
		Entry("Soybeans", [Allergen.Soybeans], [FoodGroup.Soy], "soya beans", "soja", "sojabonen"),
		Entry("Soy", [Allergen.Soybeans], [FoodGroup.Soy], "soya"),

		// Someone told to avoid nuts may well mean peanuts too, so both are left out.
		Entry("Nuts", [Allergen.Nuts, Allergen.Peanuts], [FoodGroup.Nuts], "nut", "tree nuts", "noix", "fruits à coque", "fruits a coque", "noten", "boomnoten"),
		Entry("Celery", [Allergen.Celery], [], "céleri", "celeri", "selderij"),
		Entry("Mustard", [Allergen.Mustard], [], "moutarde", "mosterd"),
		Entry("Sesame", [Allergen.Sesame], [], "sésame", "sesam"),
		Entry("Sulphites", [Allergen.Sulphites], [], "sulfites", "sulfiet", "sulfieten"),
		Entry("Lupin", [Allergen.Lupin], [], "lupine"),

		// Pig meat is commonly counted as red meat, so avoiding red meat leaves it out too.
		Entry("RedMeat", [], [FoodGroup.RedMeat, FoodGroup.Pork], "red meat", "viande rouge", "rood vlees"),
		Entry("Pork", [], [FoodGroup.Pork], "porc", "pig meat", "varkensvlees", "varken"),
		Entry("Poultry", [], [FoodGroup.Poultry], "volaille", "gevogelte", "kip", "chicken", "poulet"),
		Entry("Legumes", [], [FoodGroup.Legumes], "pulses", "légumineuses", "legumineuses", "peulvruchten"),
		Entry("Grapefruit", [], [FoodGroup.Grapefruit], "pamplemousse", "pompelmoes"),
		Entry("Alcohol", [], [FoodGroup.Alcohol], "alcool"),
		Entry("Offal", [], [FoodGroup.Offal], "organ meat", "abats", "orgaanvlees", "slachtafval"),
		Entry("AddedSugar", [], [FoodGroup.AddedSugar], "added sugar", "sugar", "sucre ajouté", "sucre ajoute", "sucres ajoutés", "sucre", "toegevoegde suiker", "suiker"),
	];
	#endregion

	#region Public Methods
	/// <summary>
	/// Finds the entry that a term names, ignoring case and surrounding spaces.
	/// </summary>
	/// <param name="term">The canonical name or an alias.</param>
	/// <returns>The entry, or <see langword="null"/> when the term is not known.</returns>
	public static GuidanceExclusionEntry? Find(string? term)
	{
		var wanted = term?.Trim();
		return Entries.FirstOrDefault(entry => string.Equals(entry.Value, wanted, StringComparison.OrdinalIgnoreCase)
			|| entry.Terms.Contains(wanted, StringComparer.OrdinalIgnoreCase));
	}

	/// <summary>
	/// Replaces every term of a guidance by its canonical value.
	/// </summary>
	/// <param name="content">The guidance as typed.</param>
	/// <param name="ingredientIds">The ingredients that may be named by their identifier.</param>
	/// <returns>The guidance with canonical values, or a validation failure with <c>Health.Guidance.UnknownExclusion</c> that names the term.</returns>
	public static Result<GuidanceContent> Resolve(GuidanceContent content, IReadOnlyCollection<Guid> ingredientIds)
	{
		ArgumentNullException.ThrowIfNull(content);
		ArgumentNullException.ThrowIfNull(ingredientIds);
		List<string> resolved = [];
		foreach (var term in content.AvoidIngredientTags)
		{
			var value = Find(term)?.Value ?? IngredientValue(term, ingredientIds);
			if (value is null)
			{
				return Result.Failure<GuidanceContent>(GuidanceErrors.UnknownExclusion(term));
			}

			resolved.Add(value);
		}

		return content with { AvoidIngredientTags = [.. resolved.Distinct(StringComparer.Ordinal)] };
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads a term as the identifier of a known ingredient.
	/// </summary>
	/// <param name="term">The term.</param>
	/// <param name="ingredientIds">The known ingredients.</param>
	/// <returns>The identifier as stored, or <see langword="null"/>.</returns>
	private static string? IngredientValue(string? term, IReadOnlyCollection<Guid> ingredientIds) =>
		Guid.TryParse(term, CultureInfo.InvariantCulture, out var id) && ingredientIds.Contains(id) ? id.ToString("D") : null;

	/// <summary>
	/// Builds an entry.
	/// </summary>
	/// <param name="value">The canonical name.</param>
	/// <param name="allergens">The allergens excluded.</param>
	/// <param name="groups">The groups excluded.</param>
	/// <param name="terms">The other words.</param>
	/// <returns>The entry.</returns>
	private static GuidanceExclusionEntry Entry(string value, Allergen[] allergens, FoodGroup[] groups, params string[] terms) =>
		new(value, allergens, groups, terms);
	#endregion
}
