namespace Veyra.ApiService.Features.Authentication;

using Microsoft.Extensions.Options;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads the staff allow list from configuration. A change applies without a restart.
/// </summary>
/// <param name="options">The Google settings.</param>
public sealed class StaffDirectory(IOptionsMonitor<GoogleOptions> options) : IStaffDirectory
{
	#region IStaffDirectory Implementation
	/// <inheritdoc />
	public SessionKind KindFor(VerifiedIdentity identity)
	{
		ArgumentNullException.ThrowIfNull(identity);
		return IsWebClient(identity) && IsListed(identity.Subject)
			? SessionKind.Staff
			: SessionKind.Personal;
	}

	/// <inheritdoc />
	public bool IsListed(string subject) => options.CurrentValue.StaffSubjects.Contains(subject, StringComparer.Ordinal);

	/// <inheritdoc />
	public bool IsRefused(VerifiedIdentity identity)
	{
		ArgumentNullException.ThrowIfNull(identity);
		return IsWebClient(identity) && !IsListed(identity.Subject);
	}

	/// <inheritdoc />
	public bool IsWebClient(VerifiedIdentity identity)
	{
		ArgumentNullException.ThrowIfNull(identity);
		return options.CurrentValue.StaffClientIds.Contains(identity.ClientId, StringComparer.Ordinal);
	}
	#endregion
}
