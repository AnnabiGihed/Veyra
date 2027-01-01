namespace Veyra.Application.Features.Hydration.GetHydrationDay;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Hydration;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="GetHydrationDayQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="hydration">The drinks and settings.</param>
/// <param name="targetReader">The target.</param>
/// <param name="pacer">Paces the reminders of today.</param>
public sealed class GetHydrationDayQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IHydrationRepository hydration,
	HydrationTargetReader targetReader,
	HydrationPacer pacer)
	: IQueryHandler<GetHydrationDayQuery, HydrationDayView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<HydrationDayView>> Handle(GetHydrationDayQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Hydration, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<HydrationDayView>();
		}

		var target = await targetReader.ReadAsync(context.AccountId, request.Date, request.IsHot, cancellationToken).ConfigureAwait(false);
		if (target.IsFailure)
		{
			return target.ForwardFailure<HydrationDayView>();
		}

		var entries = await hydration.ListAsync(context.AccountId, request.Date, request.Date, cancellationToken).ConfigureAwait(false);
		var total = entries.Sum(entry => entry.AmountMl);
		var reminders = await pacer.TodayAsync(context.AccountId, request.Date, target.Value.TargetMl, entries, cancellationToken).ConfigureAwait(false);
		var remaining = Math.Max(0, target.Value.TargetMl - total);
		return new HydrationDayView(request.Date, target.Value, total, remaining, entries.Select(WaterEntryView.From).ToList(), reminders);
	}
	#endregion
}
