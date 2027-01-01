namespace Veyra.Domain.Features.Catalog;

using System.Text.Json.Serialization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds energy and nutrients of an amount of food; in the catalogue the amount is 100 grams or millilitres.
/// </summary>
/// <param name="Kcal">Energy in kilocalories.</param>
/// <param name="Protein">Protein in grams.</param>
/// <param name="Carbohydrate">Carbohydrate in grams.</param>
/// <param name="Sugars">Sugars in grams.</param>
/// <param name="Fat">Fat in grams.</param>
/// <param name="SaturatedFat">Saturated fat in grams.</param>
/// <param name="Fibre">Fibre in grams.</param>
/// <param name="Salt">Salt in grams.</param>
public sealed record Nutrients(
	decimal Kcal,
	decimal Protein,
	decimal Carbohydrate,
	decimal Sugars,
	decimal Fat,
	decimal SaturatedFat,
	decimal Fibre,
	decimal Salt)
{
	#region Constants
	/// <summary>
	/// The most energy 100 grams can hold.
	/// </summary>
	private const decimal MaximumKcal = 1000m;

	/// <summary>
	/// The most grams of one nutrient in 100 grams.
	/// </summary>
	private const decimal MaximumGrams = 100m;

	/// <summary>
	/// The decimals shown to people.
	/// </summary>
	private const int ShownDecimals = 1;
	#endregion

	#region Static Instances
	/// <summary>
	/// Gets an amount without any energy or nutrients.
	/// </summary>
	public static Nutrients Zero { get; } = new(0, 0, 0, 0, 0, 0, 0, 0);
	#endregion

	#region Properties
	/// <summary>
	/// Gets a value indicating whether the values are possible for 100 grams or millilitres.
	/// </summary>
	[JsonIgnore]
	public bool IsValidPerHundred =>
		Kcal is >= 0 and <= MaximumKcal
		&& new[] { Protein, Carbohydrate, Sugars, Fat, SaturatedFat, Fibre, Salt }.All(value => value is >= 0 and <= MaximumGrams);
	#endregion

	#region Public Methods
	/// <summary>
	/// Calculates the values of another amount.
	/// </summary>
	/// <param name="factor">The amount relative to this one.</param>
	/// <returns>The scaled values.</returns>
	public Nutrients Scale(decimal factor) => new(
		Kcal * factor,
		Protein * factor,
		Carbohydrate * factor,
		Sugars * factor,
		Fat * factor,
		SaturatedFat * factor,
		Fibre * factor,
		Salt * factor);

	/// <summary>
	/// Adds two amounts.
	/// </summary>
	/// <param name="other">The other amount.</param>
	/// <returns>The sum.</returns>
	public Nutrients Plus(Nutrients other)
	{
		ArgumentNullException.ThrowIfNull(other);
		return new(
			Kcal + other.Kcal,
			Protein + other.Protein,
			Carbohydrate + other.Carbohydrate,
			Sugars + other.Sugars,
			Fat + other.Fat,
			SaturatedFat + other.SaturatedFat,
			Fibre + other.Fibre,
			Salt + other.Salt);
	}

	/// <summary>
	/// Rounds the values to what people read.
	/// </summary>
	/// <returns>The rounded values.</returns>
	public Nutrients Rounded() => new(
		Round(Kcal),
		Round(Protein),
		Round(Carbohydrate),
		Round(Sugars),
		Round(Fat),
		Round(SaturatedFat),
		Round(Fibre),
		Round(Salt));
	#endregion

	#region Private Helpers
	/// <summary>
	/// Rounds half away from zero to the shown decimals.
	/// </summary>
	/// <param name="value">The digits.</param>
	/// <returns>The rounded value.</returns>
	private static decimal Round(decimal value) => Math.Round(value, ShownDecimals, MidpointRounding.AwayFromZero);
	#endregion
}
