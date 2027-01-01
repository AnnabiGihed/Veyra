namespace Veyra.Application.Features.Shopping.GetList;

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
/// Purpose     : Handles <see cref="GetCurrentShoppingListQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switches.</param>
/// <param name="lists">The lists.</param>
/// <param name="views">The display of lists.</param>
public sealed class GetCurrentShoppingListQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IShoppingListRepository lists,
	ShoppingViews views)
	: IQueryHandler<GetCurrentShoppingListQuery, ShoppingListView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<ShoppingListView>> Handle(GetCurrentShoppingListQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Shopping, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<ShoppingListView>();
		}

		var list = await lists.FindCurrentAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		return list is null
			? Result.Failure<ShoppingListView>(ShoppingErrors.ListNotFound, ResultExceptionType.NotFound)
			: await views.ComposeAsync(list, context.AccountId, cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
