namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names the revision a change starts from.
/// </summary>
/// <param name="ExpectedRevision">The revision that was read.</param>
public sealed record MealRevisionRequest(
	int ExpectedRevision);
