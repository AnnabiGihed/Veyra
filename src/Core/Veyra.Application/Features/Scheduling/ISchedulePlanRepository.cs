namespace Veyra.Application.Features.Scheduling;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores confirmed plan revisions; every read is limited to one account.
/// </summary>
public interface ISchedulePlanRepository
{
	#region Methods
	/// <summary>
	/// Finds the revision in force with its alarms and tasks.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The tracked revision, or <see langword="null"/>.</returns>
	Task<SchedulePlan?> FindActiveAsync(AccountId accountId, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the revisions that cover any date of a range, for reading only.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="firstDate">The first date.</param>
	/// <param name="lastDate">The last date.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The revisions, oldest first.</returns>
	Task<IReadOnlyList<SchedulePlan>> ListCoveringAsync(AccountId accountId, DateOnly firstDate, DateOnly lastDate, CancellationToken cancellationToken);

	/// <summary>
	/// Stages a new revision.
	/// </summary>
	/// <param name="plan">The revision.</param>
	void Add(SchedulePlan plan);

	/// <summary>
	/// Finds the newest plan revision that holds an occurrence, ready to be changed.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="stableId">The identifier of the occurrence.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The plan, or null when no plan of the account holds the occurrence.</returns>
	Task<SchedulePlan?> FindLatestWithOccurrenceAsync(AccountId accountId, Guid stableId, CancellationToken cancellationToken);
	#endregion
}
