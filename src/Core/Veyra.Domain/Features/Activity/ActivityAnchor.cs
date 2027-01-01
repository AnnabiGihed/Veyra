namespace Veyra.Domain.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : What a planned slot is tied to.
/// </summary>
public enum ActivityAnchor
{
	/// <summary>
	/// A time of day.
	/// </summary>
	AtTime = 0,

	/// <summary>
	/// Before work.
	/// </summary>
	BeforeWork = 1,

	/// <summary>
	/// After work.
	/// </summary>
	AfterWork = 2,
}
