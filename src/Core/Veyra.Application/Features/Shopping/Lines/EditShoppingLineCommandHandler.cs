namespace Veyra.Application.Features.Shopping.Lines;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="EditShoppingLineCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="access">The lists of the account.</param>
/// <param name="builder">Finds the packs of products.</param>
/// <param name="views">The display of lists.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class EditShoppingLineCommandHandler(
	IAccountContext context,
	ShoppingListAccess access,
	ShoppingListBuilder builder,
	ShoppingViews views,
	IUnitOfWork unitOfWork)
	: ICommandHandler<EditShoppingLineCommand, ShoppingListView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<ShoppingListView>> Handle(EditShoppingLineCommand request, CancellationToken cancellationToken)
	{
		var found = await access.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
		if (found.IsFailure)
		{
			return found.ForwardFailure<ShoppingListView>();
		}

		var list = found.Value;
		var current = list.Expect(request.ExpectedVersion);
		if (current.IsFailure)
		{
			return current.ForwardFailure<ShoppingListView>();
		}

		var line = list.FindEditable(request.StableId);
		if (line.IsFailure)
		{
			return line.ForwardFailure<ShoppingListView>();
		}

		PackOption? pack = null;
		if (request.ProductId is { } productId)
		{
			pack = await builder.OptionAsync(line.Value, productId, cancellationToken).ConfigureAwait(false);
			if (pack is null)
			{
				return Result.Failure<ShoppingListView>(ShoppingErrors.ProductNotSuitable);
			}
		}

		var edited = list.EditLine(request.StableId, request.Quantity, pack);
		if (edited.IsFailure)
		{
			return edited.ForwardFailure<ShoppingListView>();
		}

		var stored = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return stored.IsSuccess
			? await views.ComposeAsync(list, context.AccountId, cancellationToken).ConfigureAwait(false)
			: stored.ForwardFailure<ShoppingListView>();
	}
	#endregion
}
