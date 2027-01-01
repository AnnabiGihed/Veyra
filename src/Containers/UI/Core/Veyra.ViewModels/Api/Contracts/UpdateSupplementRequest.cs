namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a changed item.
/// </summary>
/// <param name="Item">Everything about the supplement as it should be from now on.</param>
/// <param name="ExpectedVersion">The version that was read.</param>
public sealed record UpdateSupplementRequest(
	SupplementRequest Item,
	int ExpectedVersion);
