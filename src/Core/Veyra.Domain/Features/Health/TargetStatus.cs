namespace Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The state of a nutrition target.
/// </summary>
public enum TargetStatus
{
	/// <summary>
	/// Waits for confirmation.
	/// </summary>
	Proposed = 0,

	/// <summary>
	/// The confirmed target.
	/// </summary>
	Active = 1,

	/// <summary>
	/// Replaced by a newer target.
	/// </summary>
	Superseded = 2,

	/// <summary>
	/// Refused by the person.
	/// </summary>
	Rejected = 3,
}
