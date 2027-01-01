namespace Veyra.Application.Features.Health;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores weights; every read is limited to one account.
/// </summary>
public interface IWeightRepository
{
	#region Methods
	/// <summary>
	/// Lists weights of a period in date order.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="firstDate">The first date.</param>
	/// <param name="lastDate">The last date.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The entries.</returns>
	Task<IReadOnlyList<WeightEntry>> ListAsync(AccountId accountId, DateOnly firstDate, DateOnly lastDate, CancellationToken cancellationToken);

	/// <summary>
	/// Finds the newest weight by date.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The entry, or null.</returns>
	Task<WeightEntry?> FindLatestAsync(AccountId accountId, CancellationToken cancellationToken);

	/// <summary>
	/// Finds the newest weight by date when one entry is about to be removed.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="excluded">The entry to leave out.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The newest other entry, or null.</returns>
	Task<WeightEntry?> FindLatestExceptAsync(AccountId accountId, WeightEntryId excluded, CancellationToken cancellationToken);

	/// <summary>
	/// Finds one entry.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="id">The entry.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The entry, or null when it is not one of this account.</returns>
	Task<WeightEntry?> FindAsync(AccountId accountId, WeightEntryId id, CancellationToken cancellationToken);

	/// <summary>
	/// Finds an imported entry.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="sourceId">The identifier at the source.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The entry, or null.</returns>
	Task<WeightEntry?> FindBySourceAsync(AccountId accountId, string sourceId, CancellationToken cancellationToken);

	/// <summary>
	/// Checks whether a weight was typed for a date.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="day">The date.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>True when there is one.</returns>
	Task<bool> HasManualAsync(AccountId accountId, DateOnly day, CancellationToken cancellationToken);

	/// <summary>
	/// Stages a new entry.
	/// </summary>
	/// <param name="entry">The entry.</param>
	void Add(WeightEntry entry);

	/// <summary>
	/// Stages a removal.
	/// </summary>
	/// <param name="entry">The entry.</param>
	void Remove(WeightEntry entry);
	#endregion
}
