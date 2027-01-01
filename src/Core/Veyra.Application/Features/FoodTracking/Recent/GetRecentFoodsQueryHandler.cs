namespace Veyra.Application.Features.FoodTracking.Recent;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles the recent list.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="entries">The entries.</param>
public sealed class GetRecentFoodsQueryHandler(IAccountContext context, IFeatureGate featureGate, IFoodEntryRepository entries)
	: IQueryHandler<GetRecentFoodsQuery, IReadOnlyList<FoodEntryView>>
{
	#region Constants
	/// <summary>
	/// How many foods are listed.
	/// </summary>
	private const int Listed = 20;

	/// <summary>
	/// How many entries are looked through.
	/// </summary>
	private const int Scanned = 200;
	#endregion

	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<IReadOnlyList<FoodEntryView>>> Handle(GetRecentFoodsQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.FoodTracking, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<IReadOnlyList<FoodEntryView>>();
		}

		var latest = await entries.ListRecentAsync(context.AccountId, Scanned, cancellationToken).ConfigureAwait(false);
		return latest.DistinctBy(entry => (entry.Snapshot.Source, entry.Snapshot.ReferenceId, entry.Snapshot.Name))
			.Take(Listed)
			.Select(FoodEntryView.From)
			.ToList();
	}
	#endregion
}
