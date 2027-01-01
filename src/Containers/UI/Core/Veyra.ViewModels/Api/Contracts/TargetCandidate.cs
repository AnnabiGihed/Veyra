namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The outcome of a calculation: numbers, or the reasons why there are none.
/// </summary>
/// <param name="Outcome">Whether numbers were calculated.</param>
/// <param name="Values">The energy and protein it would set.</param>
/// <param name="Reasons">The reason codes.</param>
/// <param name="PolicyVersion">The version of the policy used.</param>
/// <param name="IsReviewed">Whether that policy was approved.</param>
public sealed record TargetCandidate(
	TargetOutcome Outcome,
	TargetValues? Values,
	IReadOnlyList<TargetReason> Reasons,
	string PolicyVersion,
	bool IsReviewed);
