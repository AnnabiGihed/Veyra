namespace Veyra.Application.Features.Meals.Regenerate;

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
/// Purpose     : Handles regeneration; locked, skipped and eaten-out meals stay.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="revisions">The week in force.</param>
/// <param name="reader">The planning inputs.</param>
/// <param name="unitOfWork">Saves the revision.</param>
public sealed class RegenerateMealPlanCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	MealPlanRevisions revisions,
	MealInputReader reader,
	IUnitOfWork unitOfWork)
	: ICommandHandler<RegenerateMealPlanCommand, MealPlanView>
{
	#region Constants
	/// <summary>
	/// The days of a week.
	/// </summary>
	private const int DaysPerWeek = 7;
	#endregion

	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<MealPlanView>> Handle(RegenerateMealPlanCommand request, CancellationToken cancellationToken)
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

		var meals = active.Value.Meals();
		var inputs = await reader.ReadAsync(context.AccountId, request.Monday, meals, request.Seed, cancellationToken).ConfigureAwait(false);
		if (inputs.IsFailure)
		{
			return inputs.ForwardFailure<MealPlanView>();
		}

		if (request.Monday.AddDays(DaysPerWeek - 1) < inputs.Value.Today)
		{
			return Result.Failure<MealPlanView>(MealPlanErrors.PastWeek, ResultExceptionType.Conflict);
		}

		var planned = MealPlanner.Plan(inputs.Value.Input with { Kept = MealPlanner.KeptForRegeneration(meals, inputs.Value.Today) });
		var next = await revisions.ReviseAsync(context.AccountId, active.Value, inputs.Value, planned, cancellationToken).ConfigureAwait(false);
		var stored = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return stored.IsSuccess ? MealPlanComposer.Compose(next, inputs.Value) : stored.ForwardFailure<MealPlanView>();
	}
	#endregion
}
