namespace Veyra.Persistence.EntityFrameworkCore.Features.Sleep;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Sleep;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Sleep;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores logged nights in PostgreSQL.
/// </summary>
/// <param name="dbContext">The database context.</param>
public sealed class SleepLogRepository(VeyraDbContext dbContext) : ISleepLogRepository
{
	#region ISleepLogRepository Implementation
	/// <inheritdoc />
	public async Task<IReadOnlyList<SleepLog>> ListAsync(AccountId accountId, DateOnly firstDate, DateOnly lastDate, CancellationToken cancellationToken) =>
		await Owned(accountId).AsNoTracking()
			.Where(log => log.Date >= firstDate && log.Date <= lastDate)
			.OrderBy(log => log.Date).ThenBy(log => log.BedAtUtc)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);

	/// <inheritdoc />
	public Task<SleepLog?> FindAsync(AccountId accountId, SleepLogId id, CancellationToken cancellationToken) =>
		Owned(accountId).FirstOrDefaultAsync(log => log.Id == id, cancellationToken);

	/// <inheritdoc />
	public Task<SleepLog?> FindBySourceAsync(AccountId accountId, string sourceId, CancellationToken cancellationToken) =>
		Owned(accountId).AsNoTracking().FirstOrDefaultAsync(log => log.SourceId == sourceId, cancellationToken);

	/// <inheritdoc />
	public Task<bool> HasManualAsync(AccountId accountId, DateOnly day, CancellationToken cancellationToken) =>
		Owned(accountId).AnyAsync(log => log.Date == day && log.Source == SleepSource.Manual, cancellationToken);

	/// <inheritdoc />
	public void Add(SleepLog log) => dbContext.Add(log);

	/// <inheritdoc />
	public void Remove(SleepLog log) => dbContext.Remove(log);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Limits a query to the nights of one account.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <returns>The nights of the account.</returns>
	private IQueryable<SleepLog> Owned(AccountId accountId) => dbContext.Set<SleepLog>().Where(log => log.AccountId == accountId);
	#endregion
}
