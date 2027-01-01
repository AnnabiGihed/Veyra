namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the values of one own food while it is edited.
/// </summary>
public sealed class OwnFoodForm
{
	#region Fields
	/// <summary>
	/// The saved values that the form does not show, kept as they were.
	/// </summary>
	private FoodDetails? saved;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the food being changed, or null for a new one.
	/// </summary>
	public Guid? Id { get; private init; }

	/// <summary>
	/// Gets the version that was read.
	/// </summary>
	public int? Version { get; private init; }

	/// <summary>
	/// Gets or sets what the food is called.
	/// </summary>
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the maker, or <see langword="null"/>.
	/// </summary>
	public string? Brand { get; set; }

	/// <summary>
	/// Gets or sets the digits of the barcode, or <see langword="null"/>.
	/// </summary>
	public string? Barcode { get; set; }

	/// <summary>
	/// Gets or sets the unit the values are per hundred of.
	/// </summary>
	public MeasureUnit Unit { get; set; } = MeasureUnit.Gram;

	/// <summary>
	/// Gets or sets the size of a serving, in the unit of the food.
	/// </summary>
	public decimal? ServingSize { get; set; }

	/// <summary>
	/// Gets or sets the energy per hundred.
	/// </summary>
	public decimal? Kcal { get; set; }

	/// <summary>
	/// Gets or sets the protein per hundred.
	/// </summary>
	public decimal? Protein { get; set; }

	/// <summary>
	/// Gets or sets the carbohydrate per hundred.
	/// </summary>
	public decimal? Carbohydrate { get; set; }

	/// <summary>
	/// Gets or sets the fat per hundred.
	/// </summary>
	public decimal? Fat { get; set; }

	/// <summary>
	/// Gets or sets the allergens it contains.
	/// </summary>
	public IEnumerable<Allergen> Allergens { get; set; } = [];
	#endregion

	#region Factory Methods
	/// <summary>
	/// Takes the values of a saved food.
	/// </summary>
	/// <param name="record">The food.</param>
	/// <param name="language">The language the name is edited in.</param>
	/// <returns>A form filled with the saved food, its name in that language.</returns>
	public static OwnFoodForm From(FoodRecordView record, AppLanguage language)
	{
		ArgumentNullException.ThrowIfNull(record);
		var form = new OwnFoodForm { Id = record.Id, Version = record.Version };
		form.Fill(record.Details, language);
		return form;
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Fills the form with known values.
	/// </summary>
	/// <param name="details">The values.</param>
	/// <param name="language">The language the name is edited in.</param>
	public void Fill(FoodDetails details, AppLanguage language)
	{
		ArgumentNullException.ThrowIfNull(details);
		saved = details;
		Name = LocalizedNames.Read(details.Name, language);
		Brand = details.Brand;
		Barcode = details.Barcode ?? Barcode;
		Unit = details.Unit;
		ServingSize = details.ServingSize;
		Kcal = details.Nutrients.Kcal;
		Protein = details.Nutrients.Protein;
		Carbohydrate = details.Nutrients.Carbohydrate;
		Fat = details.Nutrients.Fat;
		Allergens = details.Allergens;
	}

	/// <summary>
	/// Tells whether the serving and every value of the label were filled in; a zero has to be typed.
	/// </summary>
	/// <returns><see langword="true"/> when no number is missing.</returns>
	public bool IsComplete() =>
		ServingSize is not null && Kcal is not null && Protein is not null && Carbohydrate is not null && Fat is not null;

	/// <summary>
	/// Builds the values the server takes.
	/// </summary>
	/// <param name="language">The language the name was written in.</param>
	/// <returns>What the server stores for the food.</returns>
	/// <exception cref="InvalidOperationException">The form is not complete.</exception>
	public SaveFoodRequest ToRequest(AppLanguage language)
	{
		if (!IsComplete())
		{
			throw new InvalidOperationException("A number of the food was not filled in.");
		}

		var nutrients = (saved?.Nutrients ?? new Nutrients(0, 0, 0, 0, 0, 0, 0, 0)) with
		{
			Kcal = Kcal.GetValueOrDefault(),
			Protein = Protein.GetValueOrDefault(),
			Carbohydrate = Carbohydrate.GetValueOrDefault(),
			Fat = Fat.GetValueOrDefault(),
		};
		var details = new FoodDetails(
			LocalizedNames.Write(saved?.Name, Name.Trim(), language),
			string.IsNullOrWhiteSpace(Brand) ? null : Brand.Trim(),
			string.IsNullOrWhiteSpace(Barcode) ? null : Barcode.Trim(),
			nutrients,
			ServingSize.GetValueOrDefault(),
			Unit,
			Allergens.ToList(),
			saved?.IngredientId,
			saved?.Source);
		return new SaveFoodRequest(details, Version);
	}
	#endregion
}
