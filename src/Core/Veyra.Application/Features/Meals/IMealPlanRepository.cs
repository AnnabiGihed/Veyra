namespace Veyra.Application.Features.Meals;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores the plan revisions of one account.
/// </summary>
public interface IMealPlanRepository
{
	#region Methods
	/// <summary>
	/// Finds one revision.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="id">The revision.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The tracked revision, or null when it is not one of this account.</returns>
	Task<MealPlan?> FindAsync(AccountId accountId, MealPlanId id, CancellationToken cancellationToken);

	/// <summary>
	/// Lists every revision of one week.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="monday">The first day.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The tracked revisions.</returns>
	Task<IReadOnlyList<MealPlan>> ListWeekAsync(AccountId accountId, DateOnly monday, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the revisions in force from a week on.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="monday">The first day of the first week.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The tracked revisions.</returns>
	Task<IReadOnlyList<MealPlan>> ListActiveFromAsync(AccountId accountId, DateOnly monday, CancellationToken cancellationToken);

	/// <summary>
	/// Finds the revision in force that holds a meal.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="stableId">The meal.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The revision, or null.</returns>
	Task<MealPlan?> FindActiveBySlotAsync(AccountId accountId, Guid stableId, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the proposals that wait for confirmation.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The tracked proposals.</returns>
	Task<IReadOnlyList<MealPlan>> ListProposedAsync(AccountId accountId, CancellationToken cancellationToken);

	/// <summary>
	/// Stages a new revision.
	/// </summary>
	/// <param name="plan">The revision.</param>
	void Add(MealPlan plan);
	#endregion
}
