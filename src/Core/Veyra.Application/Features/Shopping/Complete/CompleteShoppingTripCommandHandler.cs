namespace Veyra.Application.Features.Shopping.Complete;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="CompleteShoppingTripCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="access">The lists of the account.</param>
/// <param name="featureGate">The feature switches.</param>
/// <param name="stocker">The filling of the pantry.</param>
/// <param name="views">The display of lists.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class CompleteShoppingTripCommandHandler(
	IAccountContext context,
	ShoppingListAccess access,
	IFeatureGate featureGate,
	BoughtItemStocker stocker,
	ShoppingViews views,
	IUnitOfWork unitOfWork,
	TimeProvider clock)
	: ICommandHandler<CompleteShoppingTripCommand, ShoppingListView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<ShoppingListView>> Handle(CompleteShoppingTripCommand request, CancellationToken cancellationToken)
	{
		var found = await access.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
		if (found.IsFailure)
		{
			return found.ForwardFailure<ShoppingListView>();
		}

		var list = found.Value;
		var current = list.Expect(request.ExpectedVersion);
		var completed = current.IsFailure ? current : list.Complete(request.ActualTotalEur, clock.GetUtcNow());
		if (completed.IsFailure)
		{
			return completed.ForwardFailure<ShoppingListView>();
		}

		if (request.IsAddedToPantry)
		{
			var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Pantry, cancellationToken).ConfigureAwait(false);
			var stocked = gate.IsFailure ? gate : await stocker.StockAsync(context.AccountId, list.Lines, cancellationToken).ConfigureAwait(false);
			if (stocked.IsFailure)
			{
				return stocked.ForwardFailure<ShoppingListView>();
			}
		}

		var stored = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return stored.IsSuccess
			? await views.ComposeAsync(list, context.AccountId, cancellationToken).ConfigureAwait(false)
			: stored.ForwardFailure<ShoppingListView>();
	}
	#endregion
}
