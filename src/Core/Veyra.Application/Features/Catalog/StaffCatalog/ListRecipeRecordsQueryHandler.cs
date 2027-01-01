namespace Veyra.Application.Features.Catalog.StaffCatalog;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles the staff list of recipes.
/// </summary>
/// <param name="recipes">The recipes.</param>
public sealed class ListRecipeRecordsQueryHandler(IRecipeRepository recipes) : IQueryHandler<ListRecipeRecordsQuery, PageResult<RecipeRecordView>>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<PageResult<RecipeRecordView>>> Handle(ListRecipeRecordsQuery request, CancellationToken cancellationToken)
	{
		var search = new CatalogSearch(request.Search, request.Status, null, request.Page, request.PageSize);
		var page = await recipes.SearchAsync(search, cancellationToken).ConfigureAwait(false);
		return page.Map(RecipeRecordView.From);
	}
	#endregion
}
