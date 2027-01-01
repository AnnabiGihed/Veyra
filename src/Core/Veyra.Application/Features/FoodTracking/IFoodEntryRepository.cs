namespace Veyra.Application.Features.FoodTracking;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.FoodTracking;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores the logged food of one account.
/// </summary>
public interface IFoodEntryRepository
{
	#region Methods
	/// <summary>
	/// Finds one entry.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="id">The entry.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The tracked entry, or null when it is not one of this account.</returns>
	Task<FoodEntry?> FindAsync(AccountId accountId, FoodEntryId id, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the entries of a range of days.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="first">The first day.</param>
	/// <param name="last">The last day.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The entries in the order they were eaten.</returns>
	Task<IReadOnlyList<FoodEntry>> ListAsync(AccountId accountId, DateOnly first, DateOnly last, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the latest entries.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="count">The most entries.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The entries, newest first.</returns>
	Task<IReadOnlyList<FoodEntry>> ListRecentAsync(AccountId accountId, int count, CancellationToken cancellationToken);

	/// <summary>
	/// Stages a new entry.
	/// </summary>
	/// <param name="entry">The entry.</param>
	void Add(FoodEntry entry);

	/// <summary>
	/// Stages the removal of an entry.
	/// </summary>
	/// <param name="entry">The entry.</param>
	void Remove(FoodEntry entry);
	#endregion
}
