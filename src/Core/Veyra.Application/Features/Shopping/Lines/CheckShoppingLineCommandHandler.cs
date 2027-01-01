namespace Veyra.Application.Features.Shopping.Lines;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Operations;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="CheckShoppingLineCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="access">The lists of the account.</param>
/// <param name="replays">The guard against repeated submissions.</param>
/// <param name="views">The display of lists.</param>
/// <param name="clock">The clock.</param>
public sealed class CheckShoppingLineCommandHandler(
	IAccountContext context,
	ShoppingListAccess access,
	IReplayGuard replays,
	ShoppingViews views,
	TimeProvider clock)
	: ICommandHandler<CheckShoppingLineCommand, ShoppingListView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<ShoppingListView>> Handle(CheckShoppingLineCommand request, CancellationToken cancellationToken)
	{
		var check = request.Check;
		var found = await access.FindAsync(check.ListId, cancellationToken).ConfigureAwait(false);
		if (found.IsFailure)
		{
			return found.ForwardFailure<ShoppingListView>();
		}

		var operation = ReplayableOperation.Create(request.OperationId, request.RecordedAtUtc, check);
		var applied = await replays.ApplyOnceAsync(
			context.AccountId,
			operation,
			_ =>
			{
				// A check recorded offline dates the purchase when it was made; a phone clock that runs ahead must not.
				var now = clock.GetUtcNow();
				var doneAt = request.RecordedAtUtc < now ? request.RecordedAtUtc : now;
				var changed = check.IsChecked
					? found.Value.Buy(check.StableId, new SeenLine(check.IngredientId, check.ProductId, check.Quantity, check.Packs), check.ActualPriceEur, doneAt)
					: found.Value.Uncheck(check.StableId);
				return Task.FromResult(changed.IsSuccess ? check.StableId : changed.ForwardFailure<Guid>());
			},
			cancellationToken).ConfigureAwait(false);
		return applied.IsSuccess
			? await views.ComposeAsync(found.Value, context.AccountId, cancellationToken).ConfigureAwait(false)
			: applied.ForwardFailure<ShoppingListView>();
	}
	#endregion
}
