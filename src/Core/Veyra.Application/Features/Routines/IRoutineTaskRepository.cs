namespace Veyra.Application.Features.Routines;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Routines;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores routine tasks; every read is limited to one account.
/// </summary>
public interface IRoutineTaskRepository
{
	#region Methods
	/// <summary>
	/// Lists the tasks that are not archived.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The tracked tasks in their order.</returns>
	Task<IReadOnlyList<RoutineTask>> ListActiveAsync(AccountId accountId, CancellationToken cancellationToken);

	/// <summary>
	/// Stages a new task.
	/// </summary>
	/// <param name="task">The new routine task, stored when the unit of work saves.</param>
	void Add(RoutineTask task);
	#endregion
}
