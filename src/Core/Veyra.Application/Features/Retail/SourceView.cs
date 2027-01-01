namespace Veyra.Application.Features.Retail;

using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows a price source and the decision about it.
/// </summary>
/// <param name="Name">The source.</param>
/// <param name="IsEnabled">Whether it is switched on in this installation.</param>
/// <param name="Rights">The decision.</param>
/// <param name="EvidenceReference">Where the permission is kept.</param>
/// <param name="TermsUrl">The terms.</param>
/// <param name="ExpiresOn">The last day the grant holds.</param>
/// <param name="Version">The version to send with a change; 0 before the first decision.</param>
public sealed record SourceView(string Name, bool IsEnabled, RightsStatus Rights, string? EvidenceReference, Uri? TermsUrl, DateOnly? ExpiresOn, int Version)
{
	#region Factory Methods
	/// <summary>
	/// Shows a source.
	/// </summary>
	/// <param name="name">The source.</param>
	/// <param name="isEnabled">Whether it is switched on.</param>
	/// <param name="grant">The grant, when one was recorded.</param>
	/// <returns>The view.</returns>
	public static SourceView From(string name, bool isEnabled, SourceGrant? grant) =>
		new(name, isEnabled, grant?.Rights ?? RightsStatus.Pending, grant?.EvidenceReference, grant?.TermsUrl, grant?.ExpiresOn, grant?.Version ?? 0);
	#endregion
}
