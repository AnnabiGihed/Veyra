namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Grades the age of a price.
/// </summary>
public enum FreshnessLevel
{
	/// <summary>
	/// Fetched recently enough to rely on.
	/// </summary>
	Fresh = 0,

	/// <summary>
	/// A little old but still usable.
	/// </summary>
	Recent = 1,

	/// <summary>
	/// Old; it may no longer be right.
	/// </summary>
	Stale = 2,

	/// <summary>
	/// There is no data.
	/// </summary>
	Unavailable = 3,
}
