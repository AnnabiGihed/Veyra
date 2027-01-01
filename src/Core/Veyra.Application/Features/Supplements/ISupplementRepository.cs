namespace Veyra.Application.Features.Supplements;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Supplements;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores supplements and their doses; every read is limited to one account.
/// </summary>
public interface ISupplementRepository
{
	#region Methods
	/// <summary>
	/// Lists the items in use.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The items by name.</returns>
	Task<IReadOnlyList<Supplement>> ListAsync(AccountId accountId, CancellationToken cancellationToken);

	/// <summary>
	/// Finds one item.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="id">The item.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The item, or null when it is not one of this account or archived.</returns>
	Task<Supplement?> FindAsync(AccountId accountId, SupplementId id, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the doses of a day.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="day">The day.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The tracked doses.</returns>
	Task<IReadOnlyList<SupplementDose>> ListDosesAsync(AccountId accountId, DateOnly day, CancellationToken cancellationToken);

	/// <summary>
	/// Stages an item.
	/// </summary>
	/// <param name="supplement">The item.</param>
	void Add(Supplement supplement);

	/// <summary>
	/// Stages a dose.
	/// </summary>
	/// <param name="dose">The dose.</param>
	void Add(SupplementDose dose);
	#endregion
}
