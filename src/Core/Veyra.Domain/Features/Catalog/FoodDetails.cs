namespace Veyra.Domain.Features.Catalog;

using System.Text.Json.Serialization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries what is recorded about a product or generic food that people log.
/// </summary>
/// <param name="Name">The name.</param>
/// <param name="Brand">The brand.</param>
/// <param name="Barcode">The EAN code.</param>
/// <param name="Nutrients">The values per 100 grams or millilitres.</param>
/// <param name="ServingSize">One serving in grams or millilitres.</param>
/// <param name="Unit">Grams or millilitres.</param>
/// <param name="Allergens">The allergens it holds.</param>
/// <param name="IngredientId">The ingredient it is a product of.</param>
/// <param name="Source">Where the values came from.</param>
public sealed record FoodDetails(
	LocalizedText Name,
	string? Brand,
	string? Barcode,
	Nutrients Nutrients,
	decimal ServingSize,
	MeasureUnit Unit,
	IReadOnlyList<Allergen> Allergens,
	Guid? IngredientId,
	ContentSource? Source)
{
	#region Constants
	/// <summary>
	/// The most characters of a food's brand.
	/// </summary>
	public const int MaximumBrandLength = 80;

	/// <summary>
	/// The largest serving a food may declare, in grams or millilitres.
	/// </summary>
	public const int MaximumServingSize = 2000;
	#endregion

	#region Properties
	/// <summary>
	/// Gets a value indicating whether the details, the barcode apart, can be stored.
	/// </summary>
	[JsonIgnore]
	public bool IsValid => HasValidTexts && HasValidAmounts;

	/// <summary>
	/// Gets a value indicating whether the texts and source fit their limits.
	/// </summary>
	private bool HasValidTexts =>
		Name?.IsValid(LocalizedText.MaximumLength) == true && !(Brand?.Length > MaximumBrandLength) && Source?.IsValid != false;

	/// <summary>
	/// Gets a value indicating whether values, serving, unit and allergens are possible.
	/// </summary>
	private bool HasValidAmounts =>
		Nutrients?.IsValidPerHundred == true
		&& ServingSize is > 0 and <= MaximumServingSize
		&& Unit is MeasureUnit.Gram or MeasureUnit.Millilitre
		&& Allergens?.All(Enum.IsDefined) == true;
	#endregion
}
