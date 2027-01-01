namespace Veyra.Application.Features.Today.Sources;

using Pivot.Framework.Application.Abstractions.Messaging;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Activity.GetActivityDay;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Fills the activity of the date.
/// </summary>
/// <param name="sender">Reads the day.</param>
public sealed class ActivityTodaySource(ISender sender) : ITodaySource
{
	#region ITodaySource Implementation
	/// <inheritdoc />
	public VeyraFeature Feature => VeyraFeature.Activity;

	/// <inheritdoc />
	public async Task<Result<TodayView>> AddAsync(TodayView view, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(view);
		var day = await sender.Send(new GetActivityDayQuery(view.Date), cancellationToken).ConfigureAwait(false);
		return TodaySections.From(
			day,
			activity =>
			{
				var isEmpty = activity.Planned.Count == 0 && activity.Done.Count == 0 && activity.Pause is null;
				return view with { Activity = new TodayActivity(activity, isEmpty ? TodaySections.NothingPlanned : null) };
			},
			reason => view with { Activity = new TodayActivity(null, reason) });
	}
	#endregion
}
