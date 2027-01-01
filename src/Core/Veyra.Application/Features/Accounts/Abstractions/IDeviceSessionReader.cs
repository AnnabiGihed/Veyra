namespace Veyra.Application.Features.Accounts.Abstractions;

using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks on every request that the device of an access token is still signed in, so that sign-out and deletion
///               take effect at once (ADR-0016).
/// </summary>
public interface IDeviceSessionReader
{
	#region Methods
	/// <summary>
	/// Finds the subject of an account whose device is signed in.
	/// </summary>
	/// <param name="accountId">The account of the access token.</param>
	/// <param name="familyId">The device of the access token.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The subject, or <see langword="null"/> when the device was signed out or the account is gone.</returns>
	Task<string?> FindActiveSubjectAsync(AccountId accountId, Guid familyId, CancellationToken cancellationToken);
	#endregion
}
