namespace Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names where a catalogue entry stands.
/// </summary>
public enum CatalogStatus
{
	/// <summary>
	/// Being written; only staff see it.
	/// </summary>
	Draft = 0,

	/// <summary>
	/// Offered to everyone.
	/// </summary>
	Published = 1,

	/// <summary>
	/// No longer offered.
	/// </summary>
	Withdrawn = 2,
}
