namespace Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Identifies the versions of the inputs from which a proposal was made.
/// </summary>
/// <param name="ProfileVersion">The version of the sleep profile.</param>
/// <param name="Fingerprint">The hash of the routine tasks, the overrides of the window and the home zone.</param>
public sealed record ProposalInputs(int ProfileVersion, string Fingerprint);
