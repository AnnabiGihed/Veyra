namespace Veyra.Application.Features.Meals.GetPreferences;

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
/// Purpose     : Handles the reading of preferences.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="preferences">The preferences.</param>
public sealed class GetMealPreferencesQueryHandler(IAccountContext context, IFeatureGate featureGate, IMealPreferencesRepository preferences)
	: IQueryHandler<GetMealPreferencesQuery, MealPreferencesView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<MealPreferencesView>> Handle(GetMealPreferencesQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Meals, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<MealPreferencesView>();
		}

		var own = await preferences.FindAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		return MealPreferencesView.From(own ?? MealPreferences.Create(context.AccountId));
	}
	#endregion
}
