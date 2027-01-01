namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names the state of a price observation.
/// </summary>
public enum ObservationStatus
{
	/// <summary>
	/// Accepted.
	/// </summary>
	Accepted = 0,

	/// <summary>
	/// Quarantined.
	/// </summary>
	Quarantined = 1,

	/// <summary>
	/// Replaced.
	/// </summary>
	Replaced = 2,
}
