namespace Veyra.Persistence.EntityFrameworkCore.Features.Meals;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Meals;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Meals;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores plan revisions.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class MealPlanRepository(VeyraDbContext dbContext) : IMealPlanRepository
{
	#region IMealPlanRepository Implementation
	/// <inheritdoc />
	public Task<MealPlan?> FindAsync(AccountId accountId, MealPlanId id, CancellationToken cancellationToken) =>
		Owned(accountId).FirstOrDefaultAsync(plan => plan.Id == id, cancellationToken);

	/// <inheritdoc />
	public async Task<IReadOnlyList<MealPlan>> ListWeekAsync(AccountId accountId, DateOnly monday, CancellationToken cancellationToken) =>
		await Owned(accountId).Where(plan => plan.Monday == monday).ToListAsync(cancellationToken).ConfigureAwait(false);

	/// <inheritdoc />
	public async Task<IReadOnlyList<MealPlan>> ListActiveFromAsync(AccountId accountId, DateOnly monday, CancellationToken cancellationToken) =>
		await Owned(accountId)
			.Where(plan => plan.Monday >= monday && plan.Status == MealPlanStatus.Active)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);

	/// <inheritdoc />
	public Task<MealPlan?> FindActiveBySlotAsync(AccountId accountId, Guid stableId, CancellationToken cancellationToken) =>
		Owned(accountId).FirstOrDefaultAsync(
			plan => plan.Status == MealPlanStatus.Active && plan.Slots.Any(slot => slot.StableId == stableId),
			cancellationToken);

	/// <inheritdoc />
	public async Task<IReadOnlyList<MealPlan>> ListProposedAsync(AccountId accountId, CancellationToken cancellationToken) =>
		await Owned(accountId).Where(plan => plan.Status == MealPlanStatus.Proposed).ToListAsync(cancellationToken).ConfigureAwait(false);

	/// <inheritdoc />
	public void Add(MealPlan plan) => dbContext.Add(plan);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Narrows the revisions to one account.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <returns>The query.</returns>
	private IQueryable<MealPlan> Owned(AccountId accountId) => dbContext.Set<MealPlan>().Where(plan => plan.AccountId == accountId);
	#endregion
}
