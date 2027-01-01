namespace Veyra.Persistence.EntityFrameworkCore.Features.Shopping;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Shopping;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Shopping;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores shopping lists in PostgreSQL.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class ShoppingListRepository(VeyraDbContext dbContext) : IShoppingListRepository
{
	#region IShoppingListRepository Implementation
	/// <inheritdoc />
	public Task<ShoppingList?> FindAsync(AccountId accountId, ShoppingListId id, CancellationToken cancellationToken) =>
		Owned(accountId).FirstOrDefaultAsync(list => list.Id == id, cancellationToken);

	/// <inheritdoc />
	public Task<ShoppingList?> FindCurrentAsync(AccountId accountId, CancellationToken cancellationToken) =>
		Owned(accountId)
			.Where(list => list.Status == ShoppingListStatus.Open)
			.OrderByDescending(list => list.CreatedAtUtc)
			.FirstOrDefaultAsync(cancellationToken);

	/// <inheritdoc />
	public async Task<IReadOnlyList<ShoppingList>> ListClosedSinceAsync(AccountId accountId, DateTimeOffset sinceUtc, CancellationToken cancellationToken) =>
		await Owned(accountId)
			.Where(list => list.Status != ShoppingListStatus.Open && list.ClosedAtUtc >= sinceUtc)
			.OrderBy(list => list.ClosedAtUtc)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);

	/// <inheritdoc />
	public Task<bool> HasOpenAsync(AccountId accountId, DateOnly first, DateOnly last, CancellationToken cancellationToken) =>
		Owned(accountId).AnyAsync(list => list.Status == ShoppingListStatus.Open && list.From == first && list.To == last, cancellationToken);

	/// <inheritdoc />
	public void Add(ShoppingList list) => dbContext.Add(list);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Narrows the lists to one account.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <returns>The query.</returns>
	private IQueryable<ShoppingList> Owned(AccountId accountId) => dbContext.Set<ShoppingList>().Where(list => list.AccountId == accountId);
	#endregion
}
