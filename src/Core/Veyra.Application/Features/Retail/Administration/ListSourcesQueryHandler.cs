namespace Veyra.Application.Features.Retail.Administration;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Retail.Imports;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="ListSourcesQuery"/>.
/// </summary>
/// <param name="sources">The price sources.</param>
/// <param name="grants">The decisions.</param>
public sealed class ListSourcesQueryHandler(IEnumerable<IPriceSource> sources, ISourceGrantRepository grants)
	: IQueryHandler<ListSourcesQuery, PageResult<SourceView>>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<PageResult<SourceView>>> Handle(ListSourcesQuery request, CancellationToken cancellationToken)
	{
		var decided = await grants.ListAsync(cancellationToken).ConfigureAwait(false);
		var all = sources.OrderBy(source => source.Name, StringComparer.Ordinal)
			.Select(source => SourceView.From(source.Name, source.IsEnabled, decided.FirstOrDefault(grant => string.Equals(grant.SourceName, source.Name, StringComparison.Ordinal))))
			.ToList();
		return new PageResult<SourceView>(
			[.. all.Skip((request.Page - 1) * request.PageSize).Take(request.PageSize)],
			request.Page,
			request.PageSize,
			all.Count);
	}
	#endregion
}
