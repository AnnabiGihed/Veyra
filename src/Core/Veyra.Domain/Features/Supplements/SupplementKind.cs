namespace Veyra.Domain.Features.Supplements;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Whether an item is a supplement or a medicine.
/// </summary>
public enum SupplementKind
{
	/// <summary>
	/// A supplement.
	/// </summary>
	Supplement = 0,

	/// <summary>
	/// A medicine.
	/// </summary>
	Medicine = 1,
}
