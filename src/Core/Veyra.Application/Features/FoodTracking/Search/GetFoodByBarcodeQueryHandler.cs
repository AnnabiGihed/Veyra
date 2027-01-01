namespace Veyra.Application.Features.FoodTracking.Search;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Catalog;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles a barcode lookup in the own catalogue.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="foods">The foods.</param>
/// <param name="catalog">The language.</param>
public sealed class GetFoodByBarcodeQueryHandler(IAccountContext context, IFeatureGate featureGate, IFoodRepository foods, CatalogReader catalog)
	: IQueryHandler<GetFoodByBarcodeQuery, FoodItemView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<FoodItemView>> Handle(GetFoodByBarcodeQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.FoodTracking, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<FoodItemView>();
		}

		var barcode = Barcode.Create(request.Barcode);
		if (barcode.IsFailure)
		{
			return barcode.ForwardFailure<FoodItemView>();
		}

		var food = await foods.FindByBarcodeAsync(barcode.Value.Value, context.AccountId, cancellationToken).ConfigureAwait(false);
		if (food is null)
		{
			return Result.Failure<FoodItemView>(CatalogErrors.FoodNotFound, ResultExceptionType.NotFound);
		}

		var language = await catalog.LanguageAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		return FoodItemView.From(food, language);
	}
	#endregion
}
