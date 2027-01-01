namespace Veyra.Application.Features.Meals.Unavailable;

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
/// Purpose     : Handles the unavailable list; only weeks from the current one with an unsuitable or empty meal get a
///               revision.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="preferences">The preferences.</param>
/// <param name="plans">The plans.</param>
/// <param name="revisions">Stages revisions.</param>
/// <param name="reader">The planning inputs.</param>
/// <param name="calendar">The current date.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class SetUnavailableIngredientsCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IMealPreferencesRepository preferences,
	IMealPlanRepository plans,
	MealPlanRevisions revisions,
	MealInputReader reader,
	AccountCalendar calendar,
	IUnitOfWork unitOfWork)
	: ICommandHandler<SetUnavailableIngredientsCommand, UnavailableIngredientsView>
{
	#region Constants
	/// <summary>
	/// The days of a week.
	/// </summary>
	private const int DaysPerWeek = 7;
	#endregion

	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<UnavailableIngredientsView>> Handle(SetUnavailableIngredientsCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Meals, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<UnavailableIngredientsView>();
		}

		var own = await preferences.FindAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		if (own is null)
		{
			own = MealPreferences.Create(context.AccountId);
			preferences.Add(own);
		}

		var marked = own.MarkUnavailable(request.IngredientIds);
		if (marked.IsFailure)
		{
			return marked.ForwardFailure<UnavailableIngredientsView>();
		}

		var revised = await ReviseAsync(cancellationToken).ConfigureAwait(false);
		if (revised.IsFailure)
		{
			return revised.ForwardFailure<UnavailableIngredientsView>();
		}

		var stored = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return stored.IsSuccess
			? new UnavailableIngredientsView(MealPreferencesView.From(own), revised.Value)
			: stored.ForwardFailure<UnavailableIngredientsView>();
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Stages a revision for every week in force that the new list touches.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The new revisions, or the failure of the planning inputs.</returns>
	private async Task<Result<IReadOnlyList<MealPlanView>>> ReviseAsync(CancellationToken cancellationToken)
	{
		var today = await calendar.TodayAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var monday = today.AddDays(-(((int)today.DayOfWeek + DaysPerWeek - 1) % DaysPerWeek));
		var active = await plans.ListActiveFromAsync(context.AccountId, monday, cancellationToken).ConfigureAwait(false);
		List<MealPlanView> revised = [];
		foreach (var plan in active.OrderBy(plan => plan.Monday))
		{
			var meals = plan.Meals();
			var inputs = await reader.ReadAsync(context.AccountId, plan.Monday, meals, plan.Seed, cancellationToken).ConfigureAwait(false);
			if (inputs.IsFailure)
			{
				return inputs.ForwardFailure<IReadOnlyList<MealPlanView>>();
			}

			if (meals.Where(meal => meal.Date >= today).All(meal => meal.State != SlotState.Infeasible && MealPlanComposer.IsSuitable(meal, inputs.Value)))
			{
				continue;
			}

			var planned = MealPlanner.Plan(inputs.Value.Input with { Kept = meals, FirstOpenDate = today });
			var next = await revisions.ReviseAsync(context.AccountId, plan, inputs.Value, planned, cancellationToken).ConfigureAwait(false);
			revised.Add(MealPlanComposer.Compose(next, inputs.Value));
		}

		return revised;
	}
	#endregion
}
