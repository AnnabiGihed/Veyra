namespace Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes the decision about the rights to a price source.
/// </summary>
/// <param name="Rights">The decision.</param>
/// <param name="EvidenceReference">Where the permission or licence is kept.</param>
/// <param name="TermsUrl">The terms of the source.</param>
/// <param name="ExpiresOn">The last day the grant holds, when it ends.</param>
public sealed record GrantDetails(RightsStatus Rights, string? EvidenceReference, Uri? TermsUrl, DateOnly? ExpiresOn)
{
	#region Constants
	/// <summary>
	/// The longest reference or address.
	/// </summary>
	public const int MaximumReferenceLength = 500;
	#endregion

	#region Properties
	/// <summary>
	/// Gets a value indicating whether an approval names its evidence and the texts fit.
	/// </summary>
	public bool IsValid =>
		Enum.IsDefined(Rights)
		&& (Rights != RightsStatus.Approved || !string.IsNullOrWhiteSpace(EvidenceReference))
		&& !(EvidenceReference?.Length > MaximumReferenceLength)
		&& !(TermsUrl?.OriginalString.Length > MaximumReferenceLength);
	#endregion
}
