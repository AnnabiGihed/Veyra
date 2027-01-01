namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The state of a nutrition target.
/// </summary>
public enum TargetStatus
{
	/// <summary>
	/// Offered and waiting for an answer.
	/// </summary>
	Proposed = 0,

	/// <summary>
	/// Confirmed and in use.
	/// </summary>
	Active = 1,

	/// <summary>
	/// Replaced by a newer target.
	/// </summary>
	Superseded = 2,

	/// <summary>
	/// Turned down by the person.
	/// </summary>
	Rejected = 3,
}
