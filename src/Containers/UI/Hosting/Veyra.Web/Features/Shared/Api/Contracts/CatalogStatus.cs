namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names the state of a catalog record.
/// </summary>
public enum CatalogStatus
{
	/// <summary>
	/// Draft.
	/// </summary>
	Draft = 0,

	/// <summary>
	/// Published.
	/// </summary>
	Published = 1,

	/// <summary>
	/// Withdrawn.
	/// </summary>
	Withdrawn = 2,
}
