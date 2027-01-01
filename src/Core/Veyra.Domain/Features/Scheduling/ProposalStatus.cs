namespace Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Follows a proposal from creation to its end. Values are stored, so new ones are only appended.
/// </summary>
public enum ProposalStatus
{
	/// <summary>
	/// It waits for the person.
	/// </summary>
	Open = 0,

	/// <summary>
	/// The person confirmed it.
	/// </summary>
	Confirmed = 1,
}
