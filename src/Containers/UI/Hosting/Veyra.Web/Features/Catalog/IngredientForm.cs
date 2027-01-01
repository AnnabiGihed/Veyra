namespace Veyra.Web.Features.Catalog;

using Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds an ingredient while staff create or change it.
/// </summary>
public sealed class IngredientForm
{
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
	/// Gets or sets the allergens.
	/// </summary>
	public IEnumerable<Allergen> Allergens { get; set; } = [];

	/// <summary>
	/// Gets or sets the diets it fits.
	/// </summary>
	public IEnumerable<DietTag> DietTags { get; set; } = [];

	/// <summary>
	/// Gets or sets the food groups.
	/// </summary>
	public IEnumerable<FoodGroup> Groups { get; set; } = [];

	/// <summary>
	/// Gets or sets the free tags, separated by commas.
	/// </summary>
	public string Tags { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the unit of quantities.
	/// </summary>
	public MeasureUnit Unit { get; set; }

	/// <summary>
	/// Gets or sets the weight of one piece.
	/// </summary>
	public decimal? GramsPerPiece { get; set; }

	/// <summary>
	/// Gets or sets the days it keeps.
	/// </summary>
	public int? ShelfLifeDays { get; set; }

	/// <summary>
	/// Gets or sets the shop aisle.
	/// </summary>
	public Aisle Aisle { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether a kitchen normally has it.
	/// </summary>
	public bool IsPantryStaple { get; set; }
	#endregion

	#region Factory Methods
	/// <summary>
	/// Fills the form from a stored ingredient.
	/// </summary>
	/// <param name="record">The stored ingredient.</param>
	/// <returns>The form of a change.</returns>
	public static IngredientForm From(IngredientRecordView record)
	{
		ArgumentNullException.ThrowIfNull(record);
		var details = record.Details;
		return new IngredientForm
		{
			Id = record.Id,
			Version = record.Version,
			Name = LocalizedTextForm.From(details.Name),
			Nutrients = NutrientsForm.From(details.Nutrients),
			Source = ContentSourceForm.From(details.Source),
			Allergens = details.Allergens,
			DietTags = details.DietTags,
			Groups = details.Groups,
			Tags = string.Join(", ", details.Tags),
			Unit = details.Unit,
			GramsPerPiece = details.GramsPerPiece,
			ShelfLifeDays = details.ShelfLifeDays,
			Aisle = details.Aisle,
			IsPantryStaple = details.IsPantryStaple,
		};
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Builds the request that saves the ingredient.
	/// </summary>
	/// <returns>The request.</returns>
	public SaveIngredientRequest ToRequest() => new(
		new IngredientDetails(
			Name.ToText(),
			Nutrients.ToNutrients(),
			[.. Allergens ?? []],
			[.. DietTags ?? []],
			FormText.List(Tags),
			[.. Groups ?? []],
			Unit,
			GramsPerPiece,
			ShelfLifeDays,
			Aisle,
			IsPantryStaple,
			Source.ToSource()),
		Version);
	#endregion
}
