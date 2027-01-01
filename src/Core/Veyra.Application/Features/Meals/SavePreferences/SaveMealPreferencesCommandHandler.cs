namespace Veyra.Application.Features.Meals.SavePreferences;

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
/// Purpose     : Handles the saving of preferences.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="preferences">The preferences.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class SaveMealPreferencesCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IMealPreferencesRepository preferences,
	IUnitOfWork unitOfWork)
	: ICommandHandler<SaveMealPreferencesCommand, MealPreferencesView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<MealPreferencesView>> Handle(SaveMealPreferencesCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Meals, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<MealPreferencesView>();
		}

		var own = await preferences.FindAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var isNew = own is null;
		own ??= MealPreferences.Create(context.AccountId);
		if (request.ExpectedVersion != own.Version)
		{
			return Result.Failure<MealPreferencesView>(MealPlanErrors.PreferencesVersionMismatch, ResultExceptionType.Conflict);
		}

		var updated = own.Update(request.Details);
		if (updated.IsFailure)
		{
			return updated.ForwardFailure<MealPreferencesView>();
		}

		if (isNew)
		{
			preferences.Add(own);
		}

		var stored = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return stored.IsSuccess ? MealPreferencesView.From(own) : stored.ForwardFailure<MealPreferencesView>();
	}
	#endregion
}
