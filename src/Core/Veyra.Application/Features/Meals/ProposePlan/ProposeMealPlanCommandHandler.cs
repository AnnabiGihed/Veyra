namespace Veyra.Application.Features.Meals.ProposePlan;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Meals;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles a proposal; locked meals of the week in force are taken over.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="plans">The plans.</param>
/// <param name="reader">The planning inputs.</param>
/// <param name="unitOfWork">Saves the proposal.</param>
/// <param name="clock">The clock.</param>
public sealed class ProposeMealPlanCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IMealPlanRepository plans,
	MealInputReader reader,
	IUnitOfWork unitOfWork,
	TimeProvider clock)
	: ICommandHandler<ProposeMealPlanCommand, MealPlanView>
{
	#region Constants
	/// <summary>
	/// The days of a week.
	/// </summary>
	private const int DaysPerWeek = 7;
	#endregion

	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<MealPlanView>> Handle(ProposeMealPlanCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Meals, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<MealPlanView>();
		}

		if (request.Monday.DayOfWeek != DayOfWeek.Monday)
		{
			return Result.Failure<MealPlanView>(MealPlanErrors.NotAMonday);
		}

		var week = await plans.ListWeekAsync(context.AccountId, request.Monday, cancellationToken).ConfigureAwait(false);
		var active = week.FirstOrDefault(plan => plan.Status == MealPlanStatus.Active);
		IReadOnlyList<PlannedMeal> inForce = active?.Meals() ?? [];
		var inputs = await reader.ReadAsync(context.AccountId, request.Monday, inForce, request.Seed, cancellationToken).ConfigureAwait(false);
		if (inputs.IsFailure)
		{
			return inputs.ForwardFailure<MealPlanView>();
		}

		var today = inputs.Value.Today;
		if (request.Monday.AddDays(DaysPerWeek - 1) < today)
		{
			return Result.Failure<MealPlanView>(MealPlanErrors.PastWeek, ResultExceptionType.Conflict);
		}

		foreach (var open in week.Where(plan => plan.Status == MealPlanStatus.Proposed))
		{
			open.Supersede();
		}

		var draft = new MealPlanDraft(
			request.Monday,
			MealPlanner.Plan(inputs.Value.Input with { Kept = MealPlanner.CarriedOver(inForce, today) }),
			inputs.Value.Mark,
			request.Seed,
			inputs.Value.Policy.Policy.Version,
			inputs.Value.Policy.IsReviewed);
		var revision = week.Count == 0 ? 1 : week.Max(plan => plan.Revision) + 1;
		var proposal = MealPlan.Create(context.AccountId, draft, revision, active, MealPlanStatus.Proposed, clock.GetUtcNow());
		plans.Add(proposal);
		var stored = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return stored.IsSuccess ? MealPlanComposer.Compose(proposal, inputs.Value) : stored.ForwardFailure<MealPlanView>();
	}
	#endregion
}
