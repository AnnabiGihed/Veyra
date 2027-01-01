namespace Veyra.Application.Features.Routines;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Routines;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores the guard of each account's set of routine tasks.
/// </summary>
public interface IRoutineListRepository
{
	#region Methods
	/// <summary>
	/// Finds the list of an account.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The tracked list, or <see langword="null"/> before the first write.</returns>
	Task<RoutineList?> FindAsync(AccountId accountId, CancellationToken cancellationToken);

	/// <summary>
	/// Stages a new list.
	/// </summary>
	/// <param name="list">The list.</param>
	void Add(RoutineList list);
	#endregion
}
