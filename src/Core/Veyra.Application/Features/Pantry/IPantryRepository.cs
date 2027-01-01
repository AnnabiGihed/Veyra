namespace Veyra.Application.Features.Pantry;

using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores pantry items. Every read is limited to one account.
/// </summary>
public interface IPantryRepository
{
	#region Methods
	/// <summary>
	/// Finds an item of an account.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="id">The item.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The item, or nothing.</returns>
	Task<PantryItem?> FindAsync(AccountId accountId, PantryItemId id, CancellationToken cancellationToken);

	/// <summary>
	/// Lists every item of an account.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The items.</returns>
	Task<IReadOnlyList<PantryItem>> ListAllAsync(AccountId accountId, CancellationToken cancellationToken);

	/// <summary>
	/// Lists one page of the items of an account, the earliest expiry first.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="page">The page, from 1.</param>
	/// <param name="pageSize">The number of items on a page.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The page.</returns>
	Task<PageResult<PantryItem>> ListAsync(AccountId accountId, int page, int pageSize, CancellationToken cancellationToken);

	/// <summary>
	/// Adds an item.
	/// </summary>
	/// <param name="item">The item.</param>
	void Add(PantryItem item);

	/// <summary>
	/// Removes an item with its history.
	/// </summary>
	/// <param name="item">The item.</param>
	void Remove(PantryItem item);
	#endregion
}
