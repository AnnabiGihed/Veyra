namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Whether an item is a supplement or a medicine.
/// </summary>
public enum SupplementKind
{
	/// <summary>
	/// A food supplement.
	/// </summary>
	Supplement = 0,

	/// <summary>
	/// A medicine; the app only reminds and never advises on it.
	/// </summary>
	Medicine = 1,
}
