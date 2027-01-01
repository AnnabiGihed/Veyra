namespace Veyra.Application.Features.Retail.FindProduct;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="FindProductQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switches.</param>
/// <param name="products">The products.</param>
public sealed class FindProductQueryHandler(IAccountContext context, IFeatureGate featureGate, IProductRepository products)
	: IQueryHandler<FindProductQuery, ProductView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<ProductView>> Handle(FindProductQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Shopping, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<ProductView>();
		}

		var product = await products.FindByBarcodeAsync(request.Barcode, cancellationToken).ConfigureAwait(false);
		return product is null
			? Result.Failure<ProductView>(RetailErrors.ProductNotFound, ResultExceptionType.NotFound)
			: ProductView.From(product);
	}
	#endregion
}
