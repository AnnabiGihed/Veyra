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
/// Purpose     : Handles <see cref="ListOwnRecipesQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switches.</param>
/// <param name="recipes">The recipes.</param>
public sealed class ListOwnRecipesQueryHandler(IAccountContext context, IFeatureGate featureGate, IRecipeRepository recipes)
	: IQueryHandler<ListOwnRecipesQuery, PageResult<RecipeRecordView>>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<PageResult<RecipeRecordView>>> Handle(ListOwnRecipesQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.FoodTracking, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<PageResult<RecipeRecordView>>();
		}

		var page = await recipes.ListOwnAsync(context.AccountId, request.Page, request.PageSize, cancellationToken).ConfigureAwait(false);
		return page.Map(RecipeRecordView.From);
	}
	#endregion
}
