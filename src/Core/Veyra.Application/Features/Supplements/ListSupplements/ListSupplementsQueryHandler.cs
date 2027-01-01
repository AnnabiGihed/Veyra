namespace Veyra.Application.Features.Supplements.ListSupplements;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="ListSupplementsQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="supplements">The items.</param>
public sealed class ListSupplementsQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	ISupplementRepository supplements)
	: IQueryHandler<ListSupplementsQuery, IReadOnlyList<SupplementView>>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<IReadOnlyList<SupplementView>>> Handle(ListSupplementsQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Supplements, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<IReadOnlyList<SupplementView>>();
		}

		var items = await supplements.ListAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		return items.Select(SupplementView.From).ToList();
	}
	#endregion
}
