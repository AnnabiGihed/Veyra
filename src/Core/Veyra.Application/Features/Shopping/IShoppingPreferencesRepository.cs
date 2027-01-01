namespace Veyra.Application.Features.Shopping;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores the shopping choices.
/// </summary>
public interface IShoppingPreferencesRepository
{
	#region Methods
	/// <summary>
	/// Finds the choices of an account.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The choices, or nothing.</returns>
	Task<ShoppingPreferences?> FindAsync(AccountId accountId, CancellationToken cancellationToken);

	/// <summary>
	/// Adds the choices.
	/// </summary>
	/// <param name="preferences">The choices.</param>
	void Add(ShoppingPreferences preferences);
	#endregion
}
