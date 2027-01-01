namespace Veyra.Application.Features.Meals.ConfirmPlan;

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
/// Purpose     : Handles a confirmation; inputs and every dish must still be as proposed.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="plans">The plans.</param>
/// <param name="reader">The planning inputs.</param>
/// <param name="unitOfWork">Saves the change.</param>
/// <param name="clock">The clock.</param>
public sealed class ConfirmMealPlanCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IMealPlanRepository plans,
	MealInputReader reader,
	IUnitOfWork unitOfWork,
	TimeProvider clock)
	: ICommandHandler<ConfirmMealPlanCommand, MealPlanView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<MealPlanView>> Handle(ConfirmMealPlanCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Meals, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<MealPlanView>();
		}

		var proposal = await plans.FindAsync(context.AccountId, new MealPlanId(request.Id), cancellationToken).ConfigureAwait(false);
		if (proposal is null)
		{
			return Result.Failure<MealPlanView>(MealPlanErrors.NotFound, ResultExceptionType.NotFound);
		}

		var meals = proposal.Meals();
		var inputs = await reader.ReadAsync(context.AccountId, proposal.Monday, meals, proposal.Seed, cancellationToken).ConfigureAwait(false);
		if (inputs.IsFailure)
		{
			return inputs.ForwardFailure<MealPlanView>();
		}

		var today = inputs.Value.Today;
		var isStillSuitable = meals.Where(meal => meal.Date >= today).All(meal => MealPlanComposer.IsSuitable(meal, inputs.Value));
		var week = await plans.ListWeekAsync(context.AccountId, proposal.Monday, cancellationToken).ConfigureAwait(false);
		var active = week.FirstOrDefault(plan => plan.Status == MealPlanStatus.Active);
		var confirmed = proposal.Confirm(request.ExpectedVersion, isStillSuitable ? inputs.Value.Mark : string.Empty, active, today, clock.GetUtcNow());
		if (confirmed.IsFailure)
		{
			return confirmed.ForwardFailure<MealPlanView>();
		}

		active?.Supersede();

		var stored = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return stored.IsSuccess ? MealPlanComposer.Compose(proposal, inputs.Value) : stored.ForwardFailure<MealPlanView>();
	}
	#endregion
}
