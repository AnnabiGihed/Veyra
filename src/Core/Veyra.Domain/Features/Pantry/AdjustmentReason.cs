namespace Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says why a stored quantity changed.
/// </summary>
public enum AdjustmentReason
{
	/// <summary>
	/// Bought.
	/// </summary>
	Bought = 0,

	/// <summary>
	/// Used in cooking or eaten.
	/// </summary>
	Used = 1,

	/// <summary>
	/// Thrown away.
	/// </summary>
	Discarded = 2,

	/// <summary>
	/// Counted again.
	/// </summary>
	Corrected = 3,

	/// <summary>
	/// Set aside or released by planning.
	/// </summary>
	Planned = 4,
}
