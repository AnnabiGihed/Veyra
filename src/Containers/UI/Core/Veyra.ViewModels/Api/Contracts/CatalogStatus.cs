namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names where a catalogue entry stands.
/// </summary>
public enum CatalogStatus
{
	/// <summary>
	/// Not yet visible to others; still being checked.
	/// </summary>
	Draft = 0,

	/// <summary>
	/// Visible and usable by everyone.
	/// </summary>
	Published = 1,

	/// <summary>
	/// No longer offered; records made with it keep it.
	/// </summary>
	Withdrawn = 2,
}
