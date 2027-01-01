namespace Veyra.Application.Features.Retail.Administration;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="ListObservationsQuery"/>.
/// </summary>
/// <param name="observations">The observations.</param>
public sealed class ListObservationsQueryHandler(IPriceObservationRepository observations)
	: IQueryHandler<ListObservationsQuery, PageResult<ObservationView>>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<PageResult<ObservationView>>> Handle(ListObservationsQuery request, CancellationToken cancellationToken)
	{
		var page = await observations.ListAsync(request.Status, request.Page, request.PageSize, cancellationToken).ConfigureAwait(false);
		return page.Map(ObservationView.From);
	}
	#endregion
}
