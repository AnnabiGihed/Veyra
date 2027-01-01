namespace Veyra.Application.Features.Meals.ChangeSlot;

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
/// Purpose     : Handles a change of one meal; leftovers that lose their dish are planned again.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="revisions">The week in force.</param>
/// <param name="reader">The planning inputs.</param>
/// <param name="unitOfWork">Saves the revision.</param>
public sealed class ChangeMealSlotCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	MealPlanRevisions revisions,
	MealInputReader reader,
	IUnitOfWork unitOfWork)
	: ICommandHandler<ChangeMealSlotCommand, MealPlanView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<MealPlanView>> Handle(ChangeMealSlotCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Meals, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<MealPlanView>();
		}

		var active = await revisions.ActiveAsync(context.AccountId, request.Monday, request.ExpectedRevision, cancellationToken).ConfigureAwait(false);
		if (active.IsFailure)
		{
			return active.ForwardFailure<MealPlanView>();
		}

		var slot = active.Value.Slots.FirstOrDefault(candidate => candidate.StableId == request.StableId);
		if (slot is null)
		{
			return Result.Failure<MealPlanView>(MealPlanErrors.SlotNotFound, ResultExceptionType.NotFound);
		}

		var meals = active.Value.Meals();
		var inputs = await reader.ReadAsync(context.AccountId, request.Monday, meals, active.Value.Seed, cancellationToken).ConfigureAwait(false);
		if (inputs.IsFailure)
		{
			return inputs.ForwardFailure<MealPlanView>();
		}

		if (slot.Meal.Date < inputs.Value.Today)
		{
			return Result.Failure<MealPlanView>(MealPlanErrors.PastMeal, ResultExceptionType.Conflict);
		}

		var replacement = Replacement(request, slot.Meal, inputs.Value.Input with { Kept = meals });
		if (replacement.IsFailure)
		{
			return replacement.ForwardFailure<MealPlanView>();
		}

		var kept = meals.Select(meal => meal.Date == slot.Meal.Date && meal.Kind == slot.Meal.Kind ? replacement.Value : meal).ToList();
		var planned = MealPlanner.Plan(inputs.Value.Input with { Kept = kept });
		var next = await revisions.ReviseAsync(context.AccountId, active.Value, inputs.Value, planned, cancellationToken).ConfigureAwait(false);
		var stored = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return stored.IsSuccess ? MealPlanComposer.Compose(next, inputs.Value) : stored.ForwardFailure<MealPlanView>();
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds the meal that takes the place of the chosen one.
	/// </summary>
	/// <param name="request">The command.</param>
	/// <param name="meal">The chosen meal.</param>
	/// <param name="input">The planning input holding the whole week.</param>
	/// <returns>The meal, or a conflict when the recipe does not fit.</returns>
	private static Result<PlannedMeal> Replacement(ChangeMealSlotCommand request, PlannedMeal meal, PlannerInput input)
	{
		switch (request.Action)
		{
			case SlotAction.Swap:
				var candidate = MealPlanner.Alternatives(input, meal.Date, meal.Kind).FirstOrDefault(other => other.RecipeId == request.RecipeId);
				return candidate is null
					? Result.Failure<PlannedMeal>(MealPlanErrors.RecipeNotSuitable, ResultExceptionType.Conflict)
					: candidate with { IsLocked = meal.IsLocked };
			case SlotAction.Lock:
				return meal with { IsLocked = true };
			case SlotAction.Unlock:
				return meal with { IsLocked = false };
			case SlotAction.EatOut:
				return PlannedMeal.Without(meal.Date, meal.Kind, SlotState.EatingOut);
			case SlotAction.Skip:
				return PlannedMeal.Without(meal.Date, meal.Kind, SlotState.Skipped);
			default:
				// A planned meal without a recipe is planned again, even on a day usually eaten out.
				return PlannedMeal.Without(meal.Date, meal.Kind, SlotState.Planned);
		}
	}
	#endregion
}
