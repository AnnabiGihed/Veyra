namespace Veyra.Application.Features.Routines;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Routines;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Claims the set of routine tasks for one write.
/// </summary>
public static class RoutineListRepositoryExtensions
{
	#region Public Methods
	/// <summary>
	/// Stages a change of the guard. Call it before reading the tasks: a write saved between that read and the save then makes
	/// this one fail as a conflict.
	/// </summary>
	/// <param name="lists">The lists.</param>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the change is staged.</returns>
	public static async Task ClaimAsync(this IRoutineListRepository lists, AccountId accountId, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(lists);
		var list = await lists.FindAsync(accountId, cancellationToken).ConfigureAwait(false);
		if (list is null)
		{
			// The key of the account refuses a second first write.
			lists.Add(RoutineList.Create(accountId));
			return;
		}

		list.Touch();
	}
	#endregion
}
