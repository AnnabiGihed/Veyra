namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names the decision on the right to use a price source.
/// </summary>
public enum RightsStatus
{
	/// <summary>
	/// Pending.
	/// </summary>
	Pending = 0,

	/// <summary>
	/// Approved.
	/// </summary>
	Approved = 1,

	/// <summary>
	/// Refused.
	/// </summary>
	Refused = 2,
}
