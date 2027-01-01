namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names the unit of a stored, needed or packed quantity.
/// </summary>
public enum QuantityUnit
{
	/// <summary>
	/// Grams.
	/// </summary>
	Gram = 0,

	/// <summary>
	/// Kilograms.
	/// </summary>
	Kilogram = 1,

	/// <summary>
	/// Millilitres.
	/// </summary>
	Millilitre = 2,

	/// <summary>
	/// Litres.
	/// </summary>
	Litre = 3,

	/// <summary>
	/// Whole items.
	/// </summary>
	Piece = 4,
}
