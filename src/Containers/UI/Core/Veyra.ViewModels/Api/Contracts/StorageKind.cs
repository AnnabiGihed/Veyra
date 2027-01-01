namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names where a cooked dish is kept.
/// </summary>
public enum StorageKind
{
	/// <summary>
	/// At room temperature.
	/// </summary>
	Ambient = 0,

	/// <summary>
	/// In the refrigerator.
	/// </summary>
	Refrigerated = 1,

	/// <summary>
	/// In the freezer.
	/// </summary>
	Frozen = 2,
}
