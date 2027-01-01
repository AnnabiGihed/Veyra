namespace Veyra.Application.Features.Health;

using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The answer to a request for new targets. Without eligibility it carries reasons and advice, never a number.
/// </summary>
/// <param name="Outcome">Whether numbers were calculated.</param>
/// <param name="Reasons">The reason codes.</param>
/// <param name="PolicyVersion">The policy used.</param>
/// <param name="IsReviewed">Whether that policy was approved.</param>
/// <param name="Target">The stored proposal, only when eligible.</param>
/// <param name="Advice">What to do when there is no proposal.</param>
public sealed record TargetProposalView(
	TargetOutcome Outcome,
	IReadOnlyList<TargetReason> Reasons,
	string PolicyVersion,
	bool IsReviewed,
	TargetView? Target,
	string? Advice);
