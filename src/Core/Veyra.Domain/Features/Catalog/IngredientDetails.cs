namespace Veyra.Domain.Features.Catalog;

using System.Text.Json.Serialization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries everything staff record about an ingredient.
/// </summary>
/// <param name="Name">The name.</param>
/// <param name="Nutrients">The values per 100 grams or millilitres.</param>
/// <param name="Allergens">The allergens it holds.</param>
/// <param name="DietTags">The diets it suits.</param>
/// <param name="Tags">Free labels for the catalogue staff; safety rules never read them.</param>
/// <param name="Groups">The food groups it belongs to, which professional guidance can ask to avoid.</param>
/// <param name="Unit">Grams or millilitres the values refer to.</param>
/// <param name="GramsPerPiece">The amount of one piece, when it is counted.</param>
/// <param name="ShelfLifeDays">How long it keeps.</param>
/// <param name="Aisle">The shop aisle.</param>
/// <param name="IsPantryStaple">Whether kitchens usually hold it.</param>
/// <param name="Source">Where the values came from.</param>
public sealed record IngredientDetails(
	LocalizedText Name,
	Nutrients Nutrients,
	IReadOnlyList<Allergen> Allergens,
	IReadOnlyList<DietTag> DietTags,
	IReadOnlyList<string> Tags,
	IReadOnlyList<FoodGroup> Groups,
	MeasureUnit Unit,
	decimal? GramsPerPiece,
	int? ShelfLifeDays,
	Aisle Aisle,
	bool IsPantryStaple,
	ContentSource? Source)
{
	#region Constants
	/// <summary>
	/// The most free labels of one ingredient.
	/// </summary>
	public const int MaximumTags = 20;

	/// <summary>
	/// The most characters of one ingredient tag.
	/// </summary>
	public const int MaximumTagLength = 40;

	/// <summary>
	/// The heaviest piece, which keeps amounts calculable.
	/// </summary>
	public const int MaximumGramsPerPiece = 100000;
	#endregion

	#region Properties
	/// <summary>
	/// Gets a value indicating whether the details can be stored.
	/// </summary>
	[JsonIgnore]
	public bool IsValid => HasValidTexts && HasValidAmounts && HasKnownValues;

	/// <summary>
	/// Gets a value indicating whether the texts and source fit their limits.
	/// </summary>
	private bool HasValidTexts =>
		Name?.IsValid(LocalizedText.MaximumLength) == true
		&& Tags is { Count: <= MaximumTags }
		&& Tags.All(tag => !string.IsNullOrWhiteSpace(tag) && tag.Length <= MaximumTagLength)
		&& Source?.IsValid != false;

	/// <summary>
	/// Gets a value indicating whether values, unit, piece weight and shelf life are possible.
	/// </summary>
	private bool HasValidAmounts =>
		Nutrients?.IsValidPerHundred == true
		&& Unit is MeasureUnit.Gram or MeasureUnit.Millilitre
		&& GramsPerPiece is null or (> 0 and <= MaximumGramsPerPiece)
		&& !(ShelfLifeDays < 0);

	/// <summary>
	/// Gets a value indicating whether every enum value is known.
	/// </summary>
	private bool HasKnownValues =>
		Allergens?.All(Enum.IsDefined) == true
		&& DietTags?.All(Enum.IsDefined) == true
		&& Groups?.All(Enum.IsDefined) == true
		&& Enum.IsDefined(Aisle);
	#endregion

	#region Public Methods
	/// <summary>
	/// Converts an amount of a recipe line into grams or millilitres of this ingredient.
	/// </summary>
	/// <param name="quantity">The amount.</param>
	/// <param name="unit">The unit of the amount.</param>
	/// <returns>The base amount, or null when the ingredient does not support the unit.</returns>
	public decimal? ToBaseAmount(decimal quantity, MeasureUnit unit)
	{
		if (unit == Unit)
		{
			return quantity;
		}

		return unit == MeasureUnit.Piece && GramsPerPiece is { } perPiece ? quantity * perPiece : null;
	}
	#endregion
}
