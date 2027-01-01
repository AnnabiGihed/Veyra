namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries what the person reviewed.
/// </summary>
/// <param name="ExpectedVersion">The version of the reviewed proposal.</param>
/// <param name="AcceptConflicts">Whether conflicts and clock changes are accepted.</param>
public sealed record ConfirmProposalRequest(
	int ExpectedVersion,
	bool? AcceptConflicts);
