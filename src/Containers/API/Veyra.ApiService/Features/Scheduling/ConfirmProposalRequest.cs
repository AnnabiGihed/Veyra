namespace Veyra.ApiService.Features.Scheduling;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries what the person reviewed.
/// </summary>
public sealed record ConfirmProposalRequest
{
	#region Properties
	/// <summary>
	/// Gets the version of the reviewed proposal.
	/// </summary>
	[Required]
	public required int ExpectedVersion { get; init; }

	/// <summary>
	/// Gets whether conflicts and clock changes are accepted.
	/// </summary>
	public bool? AcceptConflicts { get; init; }
	#endregion
}
