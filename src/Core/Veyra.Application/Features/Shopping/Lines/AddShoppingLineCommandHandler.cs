namespace Veyra.Application.Features.Shopping.Lines;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Catalog;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="AddShoppingLineCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="access">The lists of the account.</param>
/// <param name="catalog">The catalogue.</param>
/// <param name="views">The display of lists.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AddShoppingLineCommandHandler(
	IAccountContext context,
	ShoppingListAccess access,
	CatalogReader catalog,
	ShoppingViews views,
	IUnitOfWork unitOfWork)
	: ICommandHandler<AddShoppingLineCommand, ShoppingListView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<ShoppingListView>> Handle(AddShoppingLineCommand request, CancellationToken cancellationToken)
	{
		var found = await access.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
		if (found.IsFailure)
		{
			return found.ForwardFailure<ShoppingListView>();
		}

		var ingredients = await catalog.AllIngredientsAsync(cancellationToken).ConfigureAwait(false);
		var language = await catalog.LanguageAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var ingredient = request.IngredientId is { } id ? ingredients.GetValueOrDefault(id) : null;
		if (request.IngredientId is not null && ingredient is null)
		{
			return Result.Failure<ShoppingListView>(ShoppingErrors.LineInvalid);
		}

		var draft = new LineDraft(
			IngredientId: request.IngredientId,
			Name: ingredient?.Name.For(language) ?? request.Name?.Trim() ?? string.Empty,
			Needed: request.Quantity,
			FromStock: 0,
			Unit: request.Unit,
			ProductId: null,
			PackQuantity: null,
			Packs: null,
			Aisle: ingredient?.Aisle ?? request.Aisle ?? Aisle.Other,
			SubstituteIds: []);
		var added = found.Value.AddLine(draft);
		if (added.IsFailure)
		{
			return added.ForwardFailure<ShoppingListView>();
		}

		var stored = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return stored.IsSuccess
			? await views.ComposeAsync(found.Value, context.AccountId, cancellationToken).ConfigureAwait(false)
			: stored.ForwardFailure<ShoppingListView>();
	}
	#endregion
}
