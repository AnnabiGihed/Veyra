namespace Veyra.ViewModels.Api.Contracts;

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
	decimal Salt);
