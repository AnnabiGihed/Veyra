namespace Veyra.Application.Features.Retail.Administration;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="GetStoreRecordQuery"/>.
/// </summary>
/// <param name="stores">The stores.</param>
public sealed class GetStoreRecordQueryHandler(IStoreRepository stores) : IQueryHandler<GetStoreRecordQuery, StoreView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<StoreView>> Handle(GetStoreRecordQuery request, CancellationToken cancellationToken)
	{
		var store = await stores.FindAsync(new StoreId(request.Id), cancellationToken).ConfigureAwait(false);
		return store is null
			? Result.Failure<StoreView>(RetailErrors.StoreNotFound, ResultExceptionType.NotFound)
			: StoreView.From(store);
	}
	#endregion
}
