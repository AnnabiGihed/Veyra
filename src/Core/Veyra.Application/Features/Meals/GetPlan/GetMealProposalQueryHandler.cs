namespace Veyra.Application.Features.Meals.GetPlan;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Meals;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles the reading of one proposal.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="plans">The plans.</param>
/// <param name="reader">The planning inputs.</param>
public sealed class GetMealProposalQueryHandler(IAccountContext context, IFeatureGate featureGate, IMealPlanRepository plans, MealInputReader reader)
	: IQueryHandler<GetMealProposalQuery, MealPlanView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<MealPlanView>> Handle(GetMealProposalQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Meals, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<MealPlanView>();
		}

		var plan = await plans.FindAsync(context.AccountId, new MealPlanId(request.Id), cancellationToken).ConfigureAwait(false);
		if (plan is null)
		{
			return Result.Failure<MealPlanView>(MealPlanErrors.NotFound, ResultExceptionType.NotFound);
		}

		var inputs = await reader.ReadAsync(context.AccountId, plan.Monday, plan.Meals(), plan.Seed, cancellationToken).ConfigureAwait(false);
		return inputs.IsSuccess ? MealPlanComposer.Compose(plan, inputs.Value) : inputs.ForwardFailure<MealPlanView>();
	}
	#endregion
}
