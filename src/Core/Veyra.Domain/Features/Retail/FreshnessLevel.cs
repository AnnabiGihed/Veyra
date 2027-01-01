namespace Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Grades the age of a price.
/// </summary>
public enum FreshnessLevel
{
	/// <summary>
	/// Younger than 24 hours.
	/// </summary>
	Fresh = 0,

	/// <summary>
	/// From 24 to under 72 hours; shown with its date.
	/// </summary>
	Recent = 1,

	/// <summary>
	/// From 72 hours to under seven days; an estimate that never ranks.
	/// </summary>
	Stale = 2,

	/// <summary>
	/// Seven days or older.
	/// </summary>
	Unavailable = 3,
}
