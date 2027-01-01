namespace Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names what the person chose on a line, which a recomputation of the list must not overwrite.
/// </summary>
[Flags]
public enum LineEdits
{
	/// <summary>
	/// Nothing was chosen; the line follows the meals.
	/// </summary>
	None = 0,

	/// <summary>
	/// The person chose the amount to buy.
	/// </summary>
	Quantity = 1,

	/// <summary>
	/// The person chose the product.
	/// </summary>
	Product = 2,
}
