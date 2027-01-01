namespace Veyra.Application.Features.Retail.Administration;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="ListStoreRecordsQuery"/>.
/// </summary>
/// <param name="stores">The stores.</param>
public sealed class ListStoreRecordsQueryHandler(IStoreRepository stores) : IQueryHandler<ListStoreRecordsQuery, PageResult<StoreView>>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<PageResult<StoreView>>> Handle(ListStoreRecordsQuery request, CancellationToken cancellationToken)
	{
		var page = await stores.ListAsync(request.Page, request.PageSize, request.Search, cancellationToken).ConfigureAwait(false);
		return page.Map(store => StoreView.From(store));
	}
	#endregion
}
