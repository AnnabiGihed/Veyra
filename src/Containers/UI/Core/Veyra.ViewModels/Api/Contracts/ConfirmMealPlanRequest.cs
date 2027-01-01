namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Confirms a proposal.
/// </summary>
/// <param name="ExpectedVersion">The version of the proposal that was read.</param>
public sealed record ConfirmMealPlanRequest(
	int ExpectedVersion);
