namespace Veyra.Application.Features.Meals.Alternatives;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Meals;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles the alternatives of a meal.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="revisions">The week in force.</param>
/// <param name="reader">The planning inputs.</param>
public sealed class GetMealAlternativesQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	MealPlanRevisions revisions,
	MealInputReader reader)
	: IQueryHandler<GetMealAlternativesQuery, IReadOnlyList<MealSlotView>>
{
	#region Constants
	/// <summary>
	/// How many alternatives are offered.
	/// </summary>
	private const int Offered = 3;
	#endregion

	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<IReadOnlyList<MealSlotView>>> Handle(GetMealAlternativesQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Meals, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<IReadOnlyList<MealSlotView>>();
		}

		var active = await revisions.ActiveAsync(context.AccountId, request.Monday, null, cancellationToken).ConfigureAwait(false);
		if (active.IsFailure)
		{
			return active.ForwardFailure<IReadOnlyList<MealSlotView>>();
		}

		var slot = active.Value.Slots.FirstOrDefault(candidate => candidate.StableId == request.StableId);
		if (slot is null)
		{
			return Result.Failure<IReadOnlyList<MealSlotView>>(MealPlanErrors.SlotNotFound, ResultExceptionType.NotFound);
		}

		var meals = active.Value.Meals();
		var inputs = await reader.ReadAsync(context.AccountId, request.Monday, meals, active.Value.Seed, cancellationToken).ConfigureAwait(false);
		if (inputs.IsFailure)
		{
			return inputs.ForwardFailure<IReadOnlyList<MealSlotView>>();
		}

		var stable = new Dictionary<(DateOnly Date, MealKind Kind), Guid> { [(slot.Meal.Date, slot.Meal.Kind)] = slot.StableId };
		return MealPlanner.Alternatives(inputs.Value.Input with { Kept = meals }, slot.Meal.Date, slot.Meal.Kind)
			.Take(Offered)
			.Select(meal => MealPlanComposer.Slot(meal, stable, inputs.Value))
			.ToList();
	}
	#endregion
}
