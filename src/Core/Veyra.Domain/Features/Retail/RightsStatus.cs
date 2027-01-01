namespace Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says whether the rights to use a price source are settled.
/// </summary>
public enum RightsStatus
{
	/// <summary>
	/// Not decided yet.
	/// </summary>
	Pending = 0,

	/// <summary>
	/// Allowed.
	/// </summary>
	Approved = 1,

	/// <summary>
	/// Not allowed.
	/// </summary>
	Refused = 2,
}
