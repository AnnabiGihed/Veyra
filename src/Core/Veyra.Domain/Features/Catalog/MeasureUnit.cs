namespace Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names how an amount is measured.
/// </summary>
public enum MeasureUnit
{
	/// <summary>
	/// Grams.
	/// </summary>
	Gram = 0,

	/// <summary>
	/// Millilitres.
	/// </summary>
	Millilitre = 1,

	/// <summary>
	/// Pieces, or servings of a recipe or food.
	/// </summary>
	Piece = 2,
}
