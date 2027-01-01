namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the version of the list that was read.
/// </summary>
/// <param name="ExpectedVersion">The version that was read.</param>
public sealed record ShoppingVersionRequest(
	int ExpectedVersion);
