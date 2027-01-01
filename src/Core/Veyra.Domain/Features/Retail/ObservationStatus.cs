namespace Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says whether an observation may be used.
/// </summary>
public enum ObservationStatus
{
	/// <summary>
	/// Usable.
	/// </summary>
	Accepted = 0,

	/// <summary>
	/// Held back for a reason.
	/// </summary>
	Quarantined = 1,

	/// <summary>
	/// Superseded by a correction.
	/// </summary>
	Replaced = 2,
}
