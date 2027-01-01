namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : What a planned slot is tied to.
/// </summary>
public enum ActivityAnchor
{
	/// <summary>
	/// At a clock time the person chose.
	/// </summary>
	AtTime = 0,

	/// <summary>
	/// Before leaving for work, planned from the sleep and commute times.
	/// </summary>
	BeforeWork = 1,

	/// <summary>
	/// After coming home from work.
	/// </summary>
	AfterWork = 2,
}
