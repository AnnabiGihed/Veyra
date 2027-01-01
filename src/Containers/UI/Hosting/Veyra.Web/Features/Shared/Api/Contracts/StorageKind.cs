namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names where a dish is kept.
/// </summary>
public enum StorageKind
{
	/// <summary>
	/// Ambient.
	/// </summary>
	Ambient = 0,

	/// <summary>
	/// Refrigerated.
	/// </summary>
	Refrigerated = 1,

	/// <summary>
	/// Frozen.
	/// </summary>
	Frozen = 2,
}
