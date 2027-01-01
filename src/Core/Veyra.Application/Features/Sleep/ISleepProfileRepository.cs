namespace Veyra.Application.Features.Sleep;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores the one sleep profile of each account.
/// </summary>
public interface ISleepProfileRepository
{
	#region Methods
	/// <summary>
	/// Finds the profile of an account.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The tracked profile, or <see langword="null"/> before the first save.</returns>
	Task<SleepProfile?> FindAsync(AccountId accountId, CancellationToken cancellationToken);

	/// <summary>
	/// Stages a new profile.
	/// </summary>
	/// <param name="profile">The profile.</param>
	void Add(SleepProfile profile);
	#endregion
}
