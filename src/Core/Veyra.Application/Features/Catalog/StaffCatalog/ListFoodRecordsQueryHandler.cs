namespace Veyra.Application.Features.Catalog.StaffCatalog;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles the staff list of foods.
/// </summary>
/// <param name="foods">The foods.</param>
public sealed class ListFoodRecordsQueryHandler(IFoodRepository foods) : IQueryHandler<ListFoodRecordsQuery, PageResult<FoodRecordView>>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<PageResult<FoodRecordView>>> Handle(ListFoodRecordsQuery request, CancellationToken cancellationToken)
	{
		var search = new CatalogSearch(request.Search, request.Status, null, request.Page, request.PageSize);
		var page = await foods.SearchAsync(search, cancellationToken).ConfigureAwait(false);
		return page.Map(FoodRecordView.From);
	}
	#endregion
}
