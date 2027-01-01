namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a new version of advice.
/// </summary>
/// <param name="Content">The advice.</param>
/// <param name="ExpectedVersion">The version that was read.</param>
public sealed record ReviseGuidanceRequest(
	GuidanceRequest Content,
	int ExpectedVersion);
