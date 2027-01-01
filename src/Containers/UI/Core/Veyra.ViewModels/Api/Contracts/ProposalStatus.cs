namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Follows a proposal from creation to its end. Values are stored, so new ones are only appended.
/// </summary>
public enum ProposalStatus
{
	/// <summary>
	/// Waiting for the person to confirm or drop it.
	/// </summary>
	Open = 0,

	/// <summary>
	/// Accepted as the plan.
	/// </summary>
	Confirmed = 1,
}
