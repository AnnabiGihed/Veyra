namespace Veyra.Application.Features.Shopping;

using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Finds a list of the signed-in account while shopping is on.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switches.</param>
/// <param name="lists">The lists.</param>
public sealed class ShoppingListAccess(IAccountContext context, IFeatureGate featureGate, IShoppingListRepository lists)
{
	#region Public Methods
	/// <summary>
	/// Finds a list.
	/// </summary>
	/// <param name="id">The list.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The list, the failure of the feature switch, or <c>Shopping.List.NotFound</c>.</returns>
	public async Task<Result<ShoppingList>> FindAsync(Guid id, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Shopping, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<ShoppingList>();
		}

		var list = await lists.FindAsync(context.AccountId, new ShoppingListId(id), cancellationToken).ConfigureAwait(false);
		return list is null ? Result.Failure<ShoppingList>(ShoppingErrors.ListNotFound, ResultExceptionType.NotFound) : list;
	}
	#endregion
}
