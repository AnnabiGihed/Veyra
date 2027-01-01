namespace Veyra.Application.Features.Sleep;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores logged nights; every read is limited to one account.
/// </summary>
public interface ISleepLogRepository
{
	#region Methods
	/// <summary>
	/// Lists the nights of a range of wake dates.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="firstDate">The first date.</param>
	/// <param name="lastDate">The last date.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The nights by date.</returns>
	Task<IReadOnlyList<SleepLog>> ListAsync(AccountId accountId, DateOnly firstDate, DateOnly lastDate, CancellationToken cancellationToken);

	/// <summary>
	/// Finds one night.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="id">The night.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The tracked night, or <see langword="null"/>.</returns>
	Task<SleepLog?> FindAsync(AccountId accountId, SleepLogId id, CancellationToken cancellationToken);

	/// <summary>
	/// Finds the night imported from a source record.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="sourceId">The identifier at the source.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The night, or <see langword="null"/>.</returns>
	Task<SleepLog?> FindBySourceAsync(AccountId accountId, string sourceId, CancellationToken cancellationToken);

	/// <summary>
	/// Checks whether a manual night exists for a wake date.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="day">The wake date.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns><see langword="true"/> when one exists.</returns>
	Task<bool> HasManualAsync(AccountId accountId, DateOnly day, CancellationToken cancellationToken);

	/// <summary>
	/// Stages a new night.
	/// </summary>
	/// <param name="log">The night.</param>
	void Add(SleepLog log);

	/// <summary>
	/// Stages the removal of a night.
	/// </summary>
	/// <param name="log">The night.</param>
	void Remove(SleepLog log);
	#endregion
}
