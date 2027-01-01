namespace Veyra.Application.Features.Catalog.StaffCatalog;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles the staff list of ingredients.
/// </summary>
/// <param name="ingredients">The ingredients.</param>
public sealed class ListIngredientRecordsQueryHandler(IIngredientRepository ingredients)
	: IQueryHandler<ListIngredientRecordsQuery, PageResult<IngredientRecordView>>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<PageResult<IngredientRecordView>>> Handle(ListIngredientRecordsQuery request, CancellationToken cancellationToken)
	{
		var search = new CatalogSearch(request.Search, request.Status, null, request.Page, request.PageSize);
		var page = await ingredients.SearchAsync(search, cancellationToken).ConfigureAwait(false);
		return page.Map(IngredientRecordView.From);
	}
	#endregion
}
