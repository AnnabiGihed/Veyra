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
/// Purpose     : Handles the reading of the week in force.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="plans">The plans.</param>
/// <param name="reader">The planning inputs.</param>
public sealed class GetMealPlanQueryHandler(IAccountContext context, IFeatureGate featureGate, IMealPlanRepository plans, MealInputReader reader)
	: IQueryHandler<GetMealPlanQuery, MealPlanView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<MealPlanView>> Handle(GetMealPlanQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Meals, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<MealPlanView>();
		}

		var week = await plans.ListWeekAsync(context.AccountId, request.Monday, cancellationToken).ConfigureAwait(false);
		var active = week.FirstOrDefault(plan => plan.Status == MealPlanStatus.Active);
		if (active is null)
		{
			return Result.Failure<MealPlanView>(MealPlanErrors.NotFound, ResultExceptionType.NotFound);
		}

		var inputs = await reader.ReadAsync(context.AccountId, active.Monday, active.Meals(), active.Seed, cancellationToken).ConfigureAwait(false);
		return inputs.IsSuccess ? MealPlanComposer.Compose(active, inputs.Value) : inputs.ForwardFailure<MealPlanView>();
	}
	#endregion
}
