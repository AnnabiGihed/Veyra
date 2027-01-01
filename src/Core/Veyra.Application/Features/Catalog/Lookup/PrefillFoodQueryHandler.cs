namespace Veyra.Application.Features.Catalog.Lookup;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="PrefillFoodQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switches.</param>
/// <param name="lookup">The outside database.</param>
public sealed class PrefillFoodQueryHandler(IAccountContext context, IFeatureGate featureGate, IFoodLookup lookup)
	: IQueryHandler<PrefillFoodQuery, FoodDetails>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<FoodDetails>> Handle(PrefillFoodQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.FoodTracking, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<FoodDetails>();
		}

		if (Barcode.Create(request.Barcode).IsFailure)
		{
			return Result.Failure<FoodDetails>(CatalogErrors.BarcodeInvalid);
		}

		return await lookup.FindAsync(request.Barcode, cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
