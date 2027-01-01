namespace Veyra.Application.Features.Pantry.ListItems;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="ListPantryItemsQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switches.</param>
/// <param name="pantry">The pantry.</param>
/// <param name="views">The naming of items.</param>
public sealed class ListPantryItemsQueryHandler(IAccountContext context, IFeatureGate featureGate, IPantryRepository pantry, PantryViews views)
	: IQueryHandler<ListPantryItemsQuery, PageResult<PantryItemView>>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<PageResult<PantryItemView>>> Handle(ListPantryItemsQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Pantry, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<PageResult<PantryItemView>>();
		}

		var page = await pantry.ListAsync(context.AccountId, request.Page, request.PageSize, cancellationToken).ConfigureAwait(false);
		var shown = await views.ComposeAsync(context.AccountId, page.Items, cancellationToken).ConfigureAwait(false);
		return new PageResult<PantryItemView>(shown, page.Page, page.PageSize, page.Total);
	}
	#endregion
}
