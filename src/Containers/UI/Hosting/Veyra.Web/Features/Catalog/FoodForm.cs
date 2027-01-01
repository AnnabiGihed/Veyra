namespace Veyra.Web.Features.Catalog;

using Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds a food while staff create or change it.
/// </summary>
public sealed class FoodForm
{
	#region Constants
	/// <summary>
	/// The serving size that a new food starts with.
	/// </summary>
	private const decimal DefaultServing = 100;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the identifier of the changed record, or nothing for a new one.
	/// </summary>
	public Guid? Id { get; private init; }

	/// <summary>
	/// Gets the version the change builds on, or nothing for a new record.
	/// </summary>
	public int? Version { get; private init; }

	/// <summary>
	/// Gets the name.
	/// </summary>
	public LocalizedTextForm Name { get; private init; } = new();

	/// <summary>
	/// Gets the values per 100 units.
	/// </summary>
	public NutrientsForm Nutrients { get; private init; } = new();

	/// <summary>
	/// Gets the origin of the content.
	/// </summary>
	public ContentSourceForm Source { get; private init; } = new();

	/// <summary>
	/// Gets or sets the brand.
	/// </summary>
	public string Brand { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the barcode.
	/// </summary>
	public string Barcode { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the size of one serving.
	/// </summary>
	public decimal ServingSize { get; set; } = DefaultServing;

	/// <summary>
	/// Gets or sets the unit of quantities.
	/// </summary>
	public MeasureUnit Unit { get; set; }

	/// <summary>
	/// Gets or sets the allergens.
	/// </summary>
	public IEnumerable<Allergen> Allergens { get; set; } = [];

	/// <summary>
	/// Gets or sets the ingredient the food is a form of.
	/// </summary>
	public Guid? IngredientId { get; set; }
	#endregion

	#region Factory Methods
	/// <summary>
	/// Fills the form from a stored food.
	/// </summary>
	/// <param name="record">The stored food.</param>
	/// <returns>The form of a change.</returns>
	public static FoodForm From(FoodRecordView record)
	{
		ArgumentNullException.ThrowIfNull(record);
		var details = record.Details;
		return new FoodForm
		{
			Id = record.Id,
			Version = record.Version,
			Name = LocalizedTextForm.From(details.Name),
			Nutrients = NutrientsForm.From(details.Nutrients),
			Source = ContentSourceForm.From(details.Source),
			Brand = details.Brand ?? string.Empty,
			Barcode = details.Barcode ?? string.Empty,
			ServingSize = details.ServingSize,
			Unit = details.Unit,
			Allergens = details.Allergens,
			IngredientId = details.IngredientId,
		};
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Builds the request that saves the food.
	/// </summary>
	/// <returns>The request.</returns>
	public SaveFoodRequest ToRequest() => new(
		new FoodDetails(
			Name.ToText(),
			FormText.Optional(Brand),
			FormText.Optional(Barcode),
			Nutrients.ToNutrients(),
			ServingSize,
			Unit,
			[.. Allergens ?? []],
			IngredientId,
			Source.ToSource()),
		Version);
	#endregion
}
