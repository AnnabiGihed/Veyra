namespace Veyra.Persistence.EntityFrameworkCore.Features.FoodTracking;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.FoodTracking;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.FoodTracking;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores logged food.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class FoodEntryRepository(VeyraDbContext dbContext) : IFoodEntryRepository
{
	#region IFoodEntryRepository Implementation
	/// <inheritdoc />
	public Task<FoodEntry?> FindAsync(AccountId accountId, FoodEntryId id, CancellationToken cancellationToken) =>
		Owned(accountId).FirstOrDefaultAsync(entry => entry.Id == id, cancellationToken);

	/// <inheritdoc />
	public async Task<IReadOnlyList<FoodEntry>> ListAsync(AccountId accountId, DateOnly first, DateOnly last, CancellationToken cancellationToken) =>
		await Owned(accountId).AsNoTracking()
			.Where(entry => entry.Date >= first && entry.Date <= last)
			.OrderBy(entry => entry.ConsumedAtUtc).ThenBy(entry => entry.Id)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);

	/// <inheritdoc />
	public async Task<IReadOnlyList<FoodEntry>> ListRecentAsync(AccountId accountId, int count, CancellationToken cancellationToken) =>
		await Owned(accountId).AsNoTracking()
			.OrderByDescending(entry => entry.ConsumedAtUtc)
			.Take(count)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);

	/// <inheritdoc />
	public void Add(FoodEntry entry) => dbContext.Add(entry);

	/// <inheritdoc />
	public void Remove(FoodEntry entry) => dbContext.Remove(entry);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Narrows the entries to one account.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <returns>The query.</returns>
	private IQueryable<FoodEntry> Owned(AccountId accountId) => dbContext.Set<FoodEntry>().Where(entry => entry.AccountId == accountId);
	#endregion
}
