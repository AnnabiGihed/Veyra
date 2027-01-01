namespace Veyra.Application.Features.Today.Sources;

using Pivot.Framework.Application.Abstractions.Messaging;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Hydration.GetHydrationDay;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Fills the water of the date.
/// </summary>
/// <param name="sender">Reads the day.</param>
public sealed class HydrationTodaySource(ISender sender) : ITodaySource
{
	#region ITodaySource Implementation
	/// <inheritdoc />
	public VeyraFeature Feature => VeyraFeature.Hydration;

	/// <inheritdoc />
	public async Task<Result<TodayView>> AddAsync(TodayView view, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(view);
		var day = await sender.Send(new GetHydrationDayQuery(view.Date, false), cancellationToken).ConfigureAwait(false);
		return TodaySections.From(
			day,
			water => view with { Hydration = new TodayHydration(water, null) },
			reason => view with { Hydration = new TodayHydration(null, reason) });
	}
	#endregion
}
