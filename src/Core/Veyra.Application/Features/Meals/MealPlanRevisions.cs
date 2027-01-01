namespace Veyra.Application.Features.Meals;

using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads the week in force and stages the revision that replaces it.
/// </summary>
/// <param name="plans">The plans.</param>
/// <param name="clock">The clock.</param>
public sealed class MealPlanRevisions(IMealPlanRepository plans, TimeProvider clock)
{
	#region Public Methods
	/// <summary>
	/// Reads the revision in force and checks that the person saw it.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="monday">The first day.</param>
	/// <param name="expectedRevision">The revision the person saw, or null when nothing is changed.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The revision, a not-found failure, or a conflict when another revision replaced the seen one.</returns>
	public async Task<Result<MealPlan>> ActiveAsync(AccountId accountId, DateOnly monday, int? expectedRevision, CancellationToken cancellationToken)
	{
		var week = await plans.ListWeekAsync(accountId, monday, cancellationToken).ConfigureAwait(false);
		var active = week.FirstOrDefault(plan => plan.Status == MealPlanStatus.Active);
		if (active is null)
		{
			return Result.Failure<MealPlan>(MealPlanErrors.NotFound, ResultExceptionType.NotFound);
		}

		return expectedRevision is { } seen && seen != active.Revision
			? Result.Failure<MealPlan>(MealPlanErrors.VersionMismatch, ResultExceptionType.Conflict)
			: active;
	}

	/// <summary>
	/// Stages a new revision in force and retires the previous one.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="active">The revision being replaced.</param>
	/// <param name="inputs">The inputs the meals were planned from.</param>
	/// <param name="meals">The new meals.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The new revision.</returns>
	public async Task<MealPlan> ReviseAsync(
		AccountId accountId,
		MealPlan active,
		MealInputs inputs,
		IReadOnlyList<PlannedMeal> meals,
		CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(active);
		ArgumentNullException.ThrowIfNull(inputs);
		var week = await plans.ListWeekAsync(accountId, active.Monday, cancellationToken).ConfigureAwait(false);
		var draft = new MealPlanDraft(
			active.Monday,
			meals,
			inputs.Mark,
			inputs.Input.Seed,
			inputs.Policy.Policy.Version,
			inputs.Policy.IsReviewed);
		var next = MealPlan.Create(accountId, draft, week.Max(plan => plan.Revision) + 1, active, MealPlanStatus.Active, clock.GetUtcNow());
		active.Supersede();
		plans.Add(next);
		return next;
	}
	#endregion
}
