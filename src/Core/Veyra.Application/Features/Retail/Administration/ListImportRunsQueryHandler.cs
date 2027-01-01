namespace Veyra.Application.Features.Retail.Administration;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="ListImportRunsQuery"/>.
/// </summary>
/// <param name="runs">The history of imports.</param>
public sealed class ListImportRunsQueryHandler(IImportRunRepository runs) : IQueryHandler<ListImportRunsQuery, PageResult<ImportRunView>>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<PageResult<ImportRunView>>> Handle(ListImportRunsQuery request, CancellationToken cancellationToken)
	{
		var page = await runs.ListAsync(request.Page, request.PageSize, cancellationToken).ConfigureAwait(false);
		return page.Map(ImportRunView.From);
	}
	#endregion
}
