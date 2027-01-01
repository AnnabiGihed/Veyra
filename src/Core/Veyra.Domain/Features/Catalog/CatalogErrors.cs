namespace Veyra.Domain.Features.Catalog;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists the failures of catalogue content.
/// </summary>
public static class CatalogErrors
{
	#region Static Instances
	/// <summary>
	/// The ingredient does not exist for this person.
	/// </summary>
	public static readonly Error IngredientNotFound = new("Catalog.Ingredient.NotFound", "The ingredient does not exist.");

	/// <summary>
	/// The food does not exist for this person.
	/// </summary>
	public static readonly Error FoodNotFound = new("Catalog.Food.NotFound", "The food does not exist.");

	/// <summary>
	/// The recipe does not exist for this person.
	/// </summary>
	public static readonly Error RecipeNotFound = new("Catalog.Recipe.NotFound", "The recipe does not exist.");

	/// <summary>
	/// An ingredient cannot be saved as given.
	/// </summary>
	public static readonly Error IngredientInvalid = new("Catalog.Ingredient.Invalid", "Give an English name, possible values per 100, known tags and a positive weight per piece.");

	/// <summary>
	/// A food cannot be saved as given.
	/// </summary>
	public static readonly Error FoodInvalid = new("Catalog.Food.Invalid", "Give an English name, possible values per 100, a unit of grams or millilitres and a serving size.");

	/// <summary>
	/// A recipe cannot be saved as given.
	/// </summary>
	public static readonly Error RecipeInvalid = new("Catalog.Recipe.Invalid", "Give a name, servings, meals, ingredient lines in a unit each ingredient supports, steps and times.");

	/// <summary>
	/// A barcode fails its length or check digit.
	/// </summary>
	public static readonly Error BarcodeInvalid = new("Catalog.Barcode.Invalid", "The barcode is not a valid EAN-8 or EAN-13 code.");

	/// <summary>
	/// Another food already carries the barcode.
	/// </summary>
	public static readonly Error BarcodeTaken = new("Catalog.Barcode.Taken", "Another food already has this barcode.");

	/// <summary>
	/// Publishing needs a source and licence.
	/// </summary>
	public static readonly Error SourceRequired = new("Catalog.Source.Required", "Record the source and licence before publishing.");

	/// <summary>
	/// A recipe uses an ingredient that is not published.
	/// </summary>
	public static readonly Error IngredientUnpublished = new("Catalog.Recipe.IngredientUnpublished", "Publish every ingredient of the recipe first.");

	/// <summary>
	/// The way an ingredient is measured cannot change under the recipes that use it.
	/// </summary>
	public static readonly Error IngredientInUse = new("Catalog.Ingredient.InUse", "Recipes use this ingredient; keep its unit and weight per piece, or add a new ingredient.");

	/// <summary>
	/// The entry changed since it was read.
	/// </summary>
	public static readonly Error VersionMismatch = new("Catalog.Entry.VersionMismatch", "The entry changed; read it again.");

	/// <summary>
	/// The status change does not apply.
	/// </summary>
	public static readonly Error StatusInvalid = new("Catalog.Entry.StatusInvalid", "The entry cannot move to this status.");

	/// <summary>
	/// The outside database knows no complete food for the barcode, or lookups are switched off.
	/// </summary>
	public static readonly Error LookupNotFound = new("Catalog.Lookup.NotFound", "No complete food is known for this barcode; enter it yourself.");

	/// <summary>
	/// The outside database cannot be reached.
	/// </summary>
	public static readonly Error LookupUnavailable = new("Catalog.Lookup.Unavailable", "The food database cannot be reached; try again later.");
	#endregion
}
