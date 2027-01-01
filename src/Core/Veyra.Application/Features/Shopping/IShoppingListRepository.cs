namespace Veyra.Application.Features.Shopping;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores shopping lists. Every read is limited to one account.
/// </summary>
public interface IShoppingListRepository
{
	#region Methods
	/// <summary>
	/// Finds a list of an account.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="id">The list.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The list, or nothing.</returns>
	Task<ShoppingList?> FindAsync(AccountId accountId, ShoppingListId id, CancellationToken cancellationToken);

	/// <summary>
	/// Finds the newest open list of an account.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The list, or nothing.</returns>
	Task<ShoppingList?> FindCurrentAsync(AccountId accountId, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the lists of an account that were completed or skipped from an instant on.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="sinceUtc">The instant.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The lists.</returns>
	Task<IReadOnlyList<ShoppingList>> ListClosedSinceAsync(AccountId accountId, DateTimeOffset sinceUtc, CancellationToken cancellationToken);

	/// <summary>
	/// Checks whether a list for a window is still open.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="first">The first day.</param>
	/// <param name="last">The last day.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns><see langword="true"/> when one is.</returns>
	Task<bool> HasOpenAsync(AccountId accountId, DateOnly first, DateOnly last, CancellationToken cancellationToken);

	/// <summary>
	/// Adds a list.
	/// </summary>
	/// <param name="list">The list.</param>
	void Add(ShoppingList list);
	#endregion
}
