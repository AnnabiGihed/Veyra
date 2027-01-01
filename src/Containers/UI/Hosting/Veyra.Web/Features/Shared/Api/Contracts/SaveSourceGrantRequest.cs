namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the decision on a price source.
/// </summary>
/// <param name="Rights">The decision.</param>
/// <param name="EvidenceReference">Where the evidence is kept.</param>
/// <param name="TermsUrl">The terms of the source.</param>
/// <param name="ExpiresOn">The last day of the right.</param>
/// <param name="ExpectedVersion">The version the change builds on.</param>
public sealed record SaveSourceGrantRequest(
	RightsStatus Rights,
	string? EvidenceReference,
	Uri? TermsUrl,
	DateOnly? ExpiresOn,
	int ExpectedVersion);
