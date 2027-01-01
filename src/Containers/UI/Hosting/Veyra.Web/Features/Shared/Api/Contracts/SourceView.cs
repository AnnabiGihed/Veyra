namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a price source and its grant.
/// </summary>
/// <param name="Name">The name.</param>
/// <param name="IsEnabled">Whether the source may import.</param>
/// <param name="Rights">The decision on the right of use.</param>
/// <param name="EvidenceReference">Where the evidence of the right is kept.</param>
/// <param name="TermsUrl">The terms of the source.</param>
/// <param name="ExpiresOn">The last day of the right.</param>
/// <param name="Version">The version that a change must name.</param>
public sealed record SourceView(
	string Name,
	bool IsEnabled,
	RightsStatus Rights,
	string? EvidenceReference,
	Uri? TermsUrl,
	DateOnly? ExpiresOn,
	int Version);
