namespace Veyra.Application.Features.Shopping.Lines;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Catalog;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="ReplaceShoppingLineCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="access">The lists of the account.</param>
/// <param name="builder">Chooses the pack of the substitute.</param>
/// <param name="safety">The dietary rules of the person.</param>
/// <param name="catalog">The ingredients.</param>
/// <param name="views">The display of lists.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReplaceShoppingLineCommandHandler(
	IAccountContext context,
	ShoppingListAccess access,
	ShoppingListBuilder builder,
	ShoppingSafety safety,
	CatalogReader catalog,
	ShoppingViews views,
	IUnitOfWork unitOfWork)
	: ICommandHandler<ReplaceShoppingLineCommand, ShoppingListView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<ShoppingListView>> Handle(ReplaceShoppingLineCommand request, CancellationToken cancellationToken)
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

		var replacement = await DescribeAsync(line.Value, request.IngredientId, cancellationToken).ConfigureAwait(false);
		var rules = await safety.RulesAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var replaced = list.ReplaceLine(request.StableId, replacement, rules);
		if (replaced.IsFailure)
		{
			return replaced.ForwardFailure<ShoppingListView>();
		}

		var stored = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return stored.IsSuccess
			? await views.ComposeAsync(list, context.AccountId, cancellationToken).ConfigureAwait(false)
			: stored.ForwardFailure<ShoppingListView>();
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Gathers what the catalogue and the shops know about the substitute.
	/// </summary>
	/// <param name="line">The line to change.</param>
	/// <param name="ingredientId">The substitute.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>What the domain needs to know about it.</returns>
	private async Task<LineReplacement> DescribeAsync(ShoppingLine line, Guid ingredientId, CancellationToken cancellationToken)
	{
		var ingredients = await catalog.PublishedIngredientsAsync(cancellationToken).ConfigureAwait(false);
		var details = ingredients.GetValueOrDefault(ingredientId);
		var language = await catalog.LanguageAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var pack = await builder.PackAsync(context.AccountId, ingredientId, line, cancellationToken).ConfigureAwait(false);
		return new LineReplacement(ingredientId, details, details?.Name.For(language) ?? string.Empty, pack);
	}
	#endregion
}
