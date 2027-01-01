namespace Veyra.ApiService.Features.Retail;

using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the decision about a price source.
/// </summary>
public sealed record SaveSourceGrantRequest
{
	#region Properties
	/// <summary>
	/// Gets the decision.
	/// </summary>
	public required RightsStatus Rights { get; init; }

	/// <summary>
	/// Gets where the permission is kept.
	/// </summary>
	[StringLength(500)]
	public string? EvidenceReference { get; init; }

	/// <summary>
	/// Gets the terms.
	/// </summary>
	public Uri? TermsUrl { get; init; }

	/// <summary>
	/// Gets the last day the grant holds.
	/// </summary>
	public DateOnly? ExpiresOn { get; init; }

	/// <summary>
	/// Gets the version that was read; 0 before the first decision.
	/// </summary>
	public required int ExpectedVersion { get; init; }
	#endregion
}
