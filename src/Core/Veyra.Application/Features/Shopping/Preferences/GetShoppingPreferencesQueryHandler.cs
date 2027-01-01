namespace Veyra.Application.Features.Shopping.Preferences;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="GetShoppingPreferencesQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switches.</param>
/// <param name="preferences">The choices.</param>
public sealed class GetShoppingPreferencesQueryHandler(IAccountContext context, IFeatureGate featureGate, IShoppingPreferencesRepository preferences)
	: IQueryHandler<GetShoppingPreferencesQuery, ShoppingPreferencesView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<ShoppingPreferencesView>> Handle(GetShoppingPreferencesQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Shopping, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<ShoppingPreferencesView>();
		}

		var own = await preferences.FindAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		return new ShoppingPreferencesView(own?.Details ?? ShoppingPreferenceDetails.Default, own?.Version ?? 0);
	}
	#endregion
}
