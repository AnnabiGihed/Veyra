namespace Veyra.Application.Features.Hydration.GetHydrationWeek;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="GetHydrationWeekQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="hydration">The drinks.</param>
public sealed class GetHydrationWeekQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IHydrationRepository hydration)
	: IQueryHandler<GetHydrationWeekQuery, IReadOnlyList<WaterDayTotal>>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<IReadOnlyList<WaterDayTotal>>> Handle(GetHydrationWeekQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Hydration, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<IReadOnlyList<WaterDayTotal>>();
		}

		var entries = await hydration.ListAsync(context.AccountId, request.Monday, request.Monday.AddDays(6), cancellationToken).ConfigureAwait(false);
		return Enumerable.Range(0, 7)
			.Select(request.Monday.AddDays)
			.Select(day => new WaterDayTotal(day, entries.Where(entry => entry.Date == day).Sum(entry => entry.AmountMl)))
			.ToList();
	}
	#endregion
}
