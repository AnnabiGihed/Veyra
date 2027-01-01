namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks to plan the unlocked meals again.
/// </summary>
/// <param name="Seed">The seed; another number gives another choice.</param>
/// <param name="ExpectedRevision">The revision that was read.</param>
public sealed record RegenerateMealPlanRequest(
	int? Seed,
	int ExpectedRevision);
