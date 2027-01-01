namespace Veyra.Persistence.EntityFrameworkCore.Features.Pantry;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Pantry;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Pantry;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores pantry items in PostgreSQL.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class PantryRepository(VeyraDbContext dbContext) : IPantryRepository
{
	#region IPantryRepository Implementation
	/// <inheritdoc />
	public Task<PantryItem?> FindAsync(AccountId accountId, PantryItemId id, CancellationToken cancellationToken) =>
		Owned(accountId).FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

	/// <inheritdoc />
	public async Task<IReadOnlyList<PantryItem>> ListAllAsync(AccountId accountId, CancellationToken cancellationToken) =>
		await Owned(accountId).ToListAsync(cancellationToken).ConfigureAwait(false);

	/// <inheritdoc />
	public async Task<PageResult<PantryItem>> ListAsync(AccountId accountId, int page, int pageSize, CancellationToken cancellationToken)
	{
		var total = await Owned(accountId).CountAsync(cancellationToken).ConfigureAwait(false);
		var items = await Owned(accountId)
			.OrderBy(item => item.ExpiresOn == null).ThenBy(item => item.ExpiresOn).ThenBy(item => item.Id)
			.Skip((page - 1) * pageSize).Take(pageSize)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		return new PageResult<PantryItem>(items, page, pageSize, total);
	}

	/// <inheritdoc />
	public void Add(PantryItem item) => dbContext.Add(item);

	/// <inheritdoc />
	public void Remove(PantryItem item) => dbContext.Remove(item);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Narrows the items to one account.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <returns>The query.</returns>
	private IQueryable<PantryItem> Owned(AccountId accountId) => dbContext.Set<PantryItem>().Where(item => item.AccountId == accountId);
	#endregion
}
