namespace Veyra.Application.Features.Catalog.ListOwn;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="ListOwnFoodsQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switches.</param>
/// <param name="foods">The foods.</param>
public sealed class ListOwnFoodsQueryHandler(IAccountContext context, IFeatureGate featureGate, IFoodRepository foods)
	: IQueryHandler<ListOwnFoodsQuery, PageResult<FoodRecordView>>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<PageResult<FoodRecordView>>> Handle(ListOwnFoodsQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.FoodTracking, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<PageResult<FoodRecordView>>();
		}

		var page = await foods.ListOwnAsync(context.AccountId, request.Page, request.PageSize, cancellationToken).ConfigureAwait(false);
		return page.Map(FoodRecordView.From);
	}
	#endregion
}
