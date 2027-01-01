namespace Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries what a person reviewed when confirming a proposal.
/// </summary>
/// <param name="ExpectedVersion">The version of the reviewed proposal.</param>
/// <param name="AcceptsConflicts">Whether the person accepts the conflicts and clock changes.</param>
public sealed record ProposalConfirmation(int ExpectedVersion, bool AcceptsConflicts);
