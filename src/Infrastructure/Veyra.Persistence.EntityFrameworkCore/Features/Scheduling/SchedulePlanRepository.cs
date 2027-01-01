namespace Veyra.Persistence.EntityFrameworkCore.Features.Scheduling;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Scheduling;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Scheduling;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores plan revisions in PostgreSQL.
/// </summary>
/// <param name="dbContext">The database context.</param>
public sealed class SchedulePlanRepository(VeyraDbContext dbContext) : ISchedulePlanRepository
{
	#region ISchedulePlanRepository Implementation
	/// <inheritdoc />
	public Task<SchedulePlan?> FindActiveAsync(AccountId accountId, CancellationToken cancellationToken) =>
		Owned(accountId).FirstOrDefaultAsync(plan => plan.IsActive, cancellationToken);

	/// <inheritdoc />
	public async Task<IReadOnlyList<SchedulePlan>> ListCoveringAsync(AccountId accountId, DateOnly firstDate, DateOnly lastDate, CancellationToken cancellationToken) =>
		await Owned(accountId).AsNoTracking()
			.Where(plan => plan.FromDate <= lastDate && plan.ToDate >= firstDate)
			.OrderBy(plan => plan.Revision)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);

	/// <inheritdoc />
	public Task<SchedulePlan?> FindLatestWithOccurrenceAsync(AccountId accountId, Guid stableId, CancellationToken cancellationToken) =>
		Owned(accountId)
			.Where(plan => plan.Occurrences.Any(task => task.StableId == stableId))
			.OrderByDescending(plan => plan.Revision)
			.FirstOrDefaultAsync(cancellationToken);

	/// <inheritdoc />
	public void Add(SchedulePlan plan) => dbContext.Add(plan);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Limits a query to the revisions of one account.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <returns>The revisions of the account.</returns>
	private IQueryable<SchedulePlan> Owned(AccountId accountId) => dbContext.Set<SchedulePlan>().Where(plan => plan.AccountId == accountId);
	#endregion
}
