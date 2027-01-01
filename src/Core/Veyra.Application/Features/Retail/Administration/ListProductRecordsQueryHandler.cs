namespace Veyra.Application.Features.Retail.Administration;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="ListProductRecordsQuery"/>.
/// </summary>
/// <param name="products">The products.</param>
public sealed class ListProductRecordsQueryHandler(IProductRepository products) : IQueryHandler<ListProductRecordsQuery, PageResult<ProductView>>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<PageResult<ProductView>>> Handle(ListProductRecordsQuery request, CancellationToken cancellationToken)
	{
		var page = await products.ListAsync(request.Page, request.PageSize, cancellationToken).ConfigureAwait(false);
		return page.Map(ProductView.From);
	}
	#endregion
}
