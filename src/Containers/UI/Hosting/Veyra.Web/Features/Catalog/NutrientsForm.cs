namespace Veyra.Web.Features.Catalog;

using Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds nutrition values while staff edit them.
/// </summary>
public sealed class NutrientsForm
{
	#region Properties
	/// <summary>
	/// Gets or sets the energy.
	/// </summary>
	public decimal? Kcal { get; set; }

	/// <summary>
	/// Gets or sets the protein.
	/// </summary>
	public decimal? Protein { get; set; }

	/// <summary>
	/// Gets or sets the carbohydrate.
	/// </summary>
	public decimal? Carbohydrate { get; set; }

	/// <summary>
	/// Gets or sets the sugars.
	/// </summary>
	public decimal? Sugars { get; set; }

	/// <summary>
	/// Gets or sets the fat.
	/// </summary>
	public decimal? Fat { get; set; }

	/// <summary>
	/// Gets or sets the saturated fat.
	/// </summary>
	public decimal? SaturatedFat { get; set; }

	/// <summary>
	/// Gets or sets the fibre.
	/// </summary>
	public decimal? Fibre { get; set; }

	/// <summary>
	/// Gets or sets the salt.
	/// </summary>
	public decimal? Salt { get; set; }
	#endregion

	#region Factory Methods
	/// <summary>
	/// Fills the form from stored values.
	/// </summary>
	/// <param name="values">The stored values.</param>
	/// <returns>The form.</returns>
	public static NutrientsForm From(Nutrients values)
	{
		ArgumentNullException.ThrowIfNull(values);
		return new NutrientsForm
		{
			Kcal = values.Kcal,
			Protein = values.Protein,
			Carbohydrate = values.Carbohydrate,
			Sugars = values.Sugars,
			Fat = values.Fat,
			SaturatedFat = values.SaturatedFat,
			Fibre = values.Fibre,
			Salt = values.Salt,
		};
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Builds the values to send; the form has required each of them.
	/// </summary>
	/// <returns>The values.</returns>
	public Nutrients ToNutrients() => new(
		Kcal.GetValueOrDefault(),
		Protein.GetValueOrDefault(),
		Carbohydrate.GetValueOrDefault(),
		Sugars.GetValueOrDefault(),
		Fat.GetValueOrDefault(),
		SaturatedFat.GetValueOrDefault(),
		Fibre.GetValueOrDefault(),
		Salt.GetValueOrDefault());
	#endregion
}
