namespace Veyra.Application.Features.Catalog.StaffCatalog;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles the reading of one shared food.
/// </summary>
/// <param name="foods">The foods.</param>
public sealed class GetFoodRecordQueryHandler(IFoodRepository foods) : IQueryHandler<GetFoodRecordQuery, FoodRecordView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<FoodRecordView>> Handle(GetFoodRecordQuery request, CancellationToken cancellationToken)
	{
		var food = await foods.FindAsync(new FoodId(request.Id), cancellationToken).ConfigureAwait(false);
		return food is null || food.OwnerAccountId is not null
			? Result.Failure<FoodRecordView>(CatalogErrors.FoodNotFound, ResultExceptionType.NotFound)
			: FoodRecordView.From(food);
	}
	#endregion
}
