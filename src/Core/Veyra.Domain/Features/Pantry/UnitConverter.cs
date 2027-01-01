namespace Veyra.Domain.Features.Pantry;

using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Converts quantities between compatible units, and refuses to guess when units do not fit each other.
/// </summary>
public static class UnitConverter
{
	#region Constants
	/// <summary>
	/// The grams in a kilogram and the millilitres in a litre.
	/// </summary>
	private const decimal ThousandPerKilo = 1000m;
	#endregion

	#region Public Methods
	/// <summary>
	/// Gives the unit of a catalogue measure.
	/// </summary>
	/// <param name="unit">The catalogue unit.</param>
	/// <returns>The matching quantity unit.</returns>
	public static QuantityUnit From(MeasureUnit unit) => unit switch
	{
		MeasureUnit.Gram => QuantityUnit.Gram,
		MeasureUnit.Millilitre => QuantityUnit.Millilitre,
		_ => QuantityUnit.Piece,
	};

	/// <summary>
	/// Converts a quantity. Mass and pieces convert through the weight of one piece; volume converts only to volume.
	/// </summary>
	/// <param name="quantity">The amount.</param>
	/// <param name="from">The unit of the amount.</param>
	/// <param name="to">The wanted unit.</param>
	/// <param name="gramsPerPiece">The weight of one piece, when known.</param>
	/// <returns>The converted amount, or <c>Pantry.Unit.Incompatible</c> when the units do not fit.</returns>
	public static Result<decimal> Convert(decimal quantity, QuantityUnit from, QuantityUnit to, decimal? gramsPerPiece)
	{
		if (from == to)
		{
			return quantity;
		}

		var source = ToBase(from, gramsPerPiece);
		var target = ToBase(to, gramsPerPiece);
		return source is { } known && target is { } wanted && known.Dimension == wanted.Dimension
			? quantity * known.Factor / wanted.Factor
			: Result.Failure<decimal>(PantryErrors.UnitIncompatible);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Expresses one unit in grams or millilitres.
	/// </summary>
	/// <param name="unit">The unit.</param>
	/// <param name="gramsPerPiece">The weight of one piece, when known.</param>
	/// <returns>The dimension and size, or nothing for a piece of unknown weight.</returns>
	private static (QuantityUnit Dimension, decimal Factor)? ToBase(QuantityUnit unit, decimal? gramsPerPiece) => unit switch
	{
		QuantityUnit.Gram => (QuantityUnit.Gram, 1m),
		QuantityUnit.Kilogram => (QuantityUnit.Gram, ThousandPerKilo),
		QuantityUnit.Millilitre => (QuantityUnit.Millilitre, 1m),
		QuantityUnit.Litre => (QuantityUnit.Millilitre, ThousandPerKilo),
		QuantityUnit.Piece when gramsPerPiece > 0 => (QuantityUnit.Gram, gramsPerPiece.Value),
		_ => null,
	};
	#endregion
}
