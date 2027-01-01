namespace Veyra.Application.Features.Catalog.Browse;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="ListIngredientsByIdQuery"/>; unknown and unpublished identifiers are left out.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="ingredients">The ingredients.</param>
/// <param name="catalog">The language.</param>
public sealed class ListIngredientsByIdQueryHandler(IAccountContext context, IIngredientRepository ingredients, CatalogReader catalog)
	: IQueryHandler<ListIngredientsByIdQuery, IReadOnlyList<IngredientSummaryView>>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<IReadOnlyList<IngredientSummaryView>>> Handle(ListIngredientsByIdQuery request, CancellationToken cancellationToken)
	{
		var language = await catalog.LanguageAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var found = await ingredients.ListPublishedByIdsAsync([.. request.Ids.Distinct().Select(id => new IngredientId(id))], cancellationToken).ConfigureAwait(false);
		return found.Select(ingredient => IngredientSummaryView.From(ingredient, language))
			.OrderBy(view => view.Name, StringComparer.Ordinal)
			.ThenBy(view => view.Id)
			.ToList();
	}
	#endregion
}
